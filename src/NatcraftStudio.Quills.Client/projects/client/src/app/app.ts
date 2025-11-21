import { Component, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { DelegateLinkContext, Explorebar, EXPLOREBAR_FACADE, ExplorebarFacadeService, GlobalNavigationSystemService, Group, Imagebar, IMAGEBAR_FACADE, ImagebarFacadeService, ImagebarViewModel, Infobar, INFOBAR_FACADE, InfobarFacadeService, IToolbarFacadeService, Link, NavLinkContext, Sidebar, SIDEBAR_FACADE, SidebarFacadeService, SidebarViewModel, SnackbarService, Spinner, Topbar, TOPBAR_FACADE, TopbarFacadeService, TopbarViewModel } from '@nat/ui';
import { combineLatest, filter, map, Observable, tap } from 'rxjs';
import { CommonModule } from '@angular/common';
import { LinkGroupSet, sidebarLinkGroups } from './app.links';
import { RouteContext, RoutingContextService, USER_PROXY } from '@nat/utils';
import { CAMPAIGN_API_BASE_URL, SentInviteResponse } from '../apis/game/campaigns';
import { LIBRARY_API_BASE_URL } from '../apis/catalog/library';
import { PLAYER_API_BASE_URL } from '../apis/game/players';
import { STORY_API_BASE_URL } from '../apis/game/story';
import { MAP_API_BASE_URL } from '../apis/atlas/map';
import { MatIconRegistry } from '@angular/material/icon';
import { AuthenticationService } from '../authentication/authentication.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { ReactiveFormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { AccountSubmissionForm } from "../authentication/components/account-submission-form/account-submission-form";
import { UserProxy } from '../authentication/user.proxy';
import { UserContext } from '../authentication/user.context';
import { CampaignGroupNavigationContext, GlobalGroupNavigationContext } from './global-links/context.global';
import { globalLinks } from './global-links/link.global';
import { SpinnerService } from '../../../ui-lib/src/lib/components/spinners/spinner/spinner.service';
import { environment } from '../environments/environment';
import { NotificationHubService } from '../authentication/notification-hub';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  selector: 'nat-root',
  imports: [
    CommonModule,
    RouterOutlet,
    Sidebar,
    Imagebar,
    Topbar,
    Infobar,
    Spinner,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    ReactiveFormsModule,
    AccountSubmissionForm
],
  templateUrl: './app.html',
  styleUrl: './app.scss',
  providers: [
    RoutingContextService,
    Spinner,
    Sidebar,
    Imagebar,
    Topbar,
    Infobar,
    Explorebar,
    SidebarFacadeService,
    TopbarFacadeService,
    InfobarFacadeService,
    ImagebarFacadeService,
    GlobalNavigationSystemService,
    RoutingContextService,
    { provide: SIDEBAR_FACADE, useExisting: SidebarFacadeService },
    { provide: TOPBAR_FACADE, useExisting:  TopbarFacadeService },
    { provide: INFOBAR_FACADE, useExisting: InfobarFacadeService },
    { provide: IMAGEBAR_FACADE, useExisting: ImagebarFacadeService },
    { provide: EXPLOREBAR_FACADE, useClass: ExplorebarFacadeService },
    { provide: CAMPAIGN_API_BASE_URL, useValue: environment.apiUrl },
    { provide: PLAYER_API_BASE_URL, useValue: environment.apiUrl },
    { provide: STORY_API_BASE_URL, useValue: environment.apiUrl },
    { provide: MAP_API_BASE_URL, useValue: environment.apiUrl },
    { provide: LIBRARY_API_BASE_URL, useValue: environment.apiUrl },
  ]
})
export class App {
  protected readonly title = signal('client');
  protected spinnerService = inject(SpinnerService);
  private snackbar = inject(SnackbarService)

  public readonly authManagement = inject(AuthenticationService);
  public readonly userProxy = inject(UserProxy);
  public readonly userContext = inject(UserContext);

  private notificationHub = inject(NotificationHubService);

  private inconRegistry = inject(MatIconRegistry);

  private readonly sidebarFacade =
    inject<IToolbarFacadeService<SidebarViewModel>>(SIDEBAR_FACADE);

  private readonly topbarFacade =
    inject<IToolbarFacadeService<TopbarViewModel>>(TOPBAR_FACADE);

  private readonly imagebarFacade = 
    inject<IToolbarFacadeService<ImagebarViewModel>>(IMAGEBAR_FACADE);

  private readonly auth = inject(AuthenticationService);

  public session$: Observable<any> | undefined;

  constructor(
    private router: Router,
    private routingContextService: RoutingContextService,
    // private navigationSystem: NavigationSystemService,
    private navSystem: GlobalNavigationSystemService
  ) {}

  ngOnInit() {
    this.notificationHub.start();
    this.inconRegistry.registerFontClassAlias('icomoon')

    this.handleRouteChange();

    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe(() => this.handleRouteChange());

    this.notificationHub.sentInvites$
      .pipe()
      .subscribe((notification: SentInviteResponse) => {
        this.snackbar.notify("New Invite received.")
        // here you can:
        // - show a snackbar
        // - refresh a list
        // - increment a badge
        console.log('New invite (real-time) in InvitesShellPage:', notification);
      });
  }

  private handleRouteChange() {
    this.routingContextService.deepestRoute();
    const params = this.routingContextService.collectParams();
    const routeContext = this.routingContextService.getRouteContext(params);
    this.routingContextService.setParamsToStore(params);
    this.routingContextService.setDataToStore();

    this.session$ = combineLatest([
      this.authManagement.isAuthenticated$, 
      this.authManagement.hasFirstLogin$, 
      this.userProxy.getUserContext()])
      .pipe(
        tap(([_, __, user]) => {
          this.navSystem.clearContexts();
          this.navSystem.registerContext(new GlobalGroupNavigationContext(globalLinks, LinkGroupSet.Main, routeContext, user));
          this.navSystem.registerContext(new CampaignGroupNavigationContext(globalLinks, LinkGroupSet.Campaign, routeContext, user));

          this._setSidebarFacadeModel(this.navSystem.getNavigationGroups() as Group[])
        }),
        map(([isAuth, hasFirstLogin, user]) => ({
        isAuth,
        hasFirstLogin,
        user
      }))
      )
    
    this._setTopbarFacadeModel();
    this._setPicturebarFacadeModel();
  }

  private _setSidebarFacadeModel(groups: Group[]) {
    this.sidebarFacade.setModel({
      groups: groups
    })
  }

  private _setTopbarFacadeModel() {
    this.topbarFacade.setModel({
      links: [
        new NavLinkContext(
            new Link(),
            "delegate-link",
            {route: "main/notifications"}
        ).asTopBarLink({
            icon: "icon-notifications"
        }),

        new NavLinkContext(
            new Link(),
            "delegate-link",
            {route: "main/settings"}
        ).asTopBarLink({
            icon: "icon-settings"
        }),

        new DelegateLinkContext(
          new Link(),
          "delegate-link",
          { delegate: () => this.auth.signout() }
        ).asTopBarLink({
          icon: "icon-sign-out"
        })
      ]
    })
  }

  private _setPicturebarFacadeModel() {
    this.imagebarFacade.setModel({
      shouldShow: false
    })    
  }
}
