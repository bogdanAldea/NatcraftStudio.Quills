import { Component, inject, signal } from '@angular/core';
import { NavigationEnd, NavigationError, Router, RouterOutlet } from '@angular/router';
import { DelegateLinkContext, Explorebar, EXPLOREBAR_FACADE, ExplorebarFacadeService, GlobalNavigationSystemService, Group, Imagebar, IMAGEBAR_FACADE, ImagebarFacadeService, ImagebarViewModel, Infobar, INFOBAR_FACADE, InfobarFacadeService, IToolbarFacadeService, Link, NavLinkContext, Sidebar, SIDEBAR_FACADE, SidebarFacadeService, SidebarViewModel, Spinner, Topbar, TOPBAR_FACADE, TopbarFacadeService, TopbarViewModel } from '@nat/ui';
import { combineLatest, filter, map, Observable, tap } from 'rxjs';
import { CommonModule } from '@angular/common';
import { LinkGroupSet } from './app.links';
import { RoutingContextService } from '@nat/utils';
import { CAMPAIGN_API_BASE_URL } from '../apis/game/campaigns';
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
import { CampaignGroupNavigationContext, GlobalGroupNavigationContext } from './global-links/context.global';
import { globalLinks } from './global-links/link.global';
import { SpinnerService } from '../../../ui-lib/src/lib/components/spinners/spinner/spinner.service';
import { environment } from '../environments/environment';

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
  public readonly title = signal('client');
  public readonly spinnerService = inject(SpinnerService);
  private readonly authManagement = inject(AuthenticationService);
  private readonly userProxy = inject(UserProxy);
  private readonly inconRegistry = inject(MatIconRegistry);
  private readonly router = inject(Router);
  private readonly routingContextService = inject(RoutingContextService);
  private readonly navSystem = inject(GlobalNavigationSystemService);
  private readonly auth = inject(AuthenticationService);

  private readonly sidebarFacade =
    inject<IToolbarFacadeService<SidebarViewModel>>(SIDEBAR_FACADE);

  private readonly topbarFacade =
    inject<IToolbarFacadeService<TopbarViewModel>>(TOPBAR_FACADE);

  private readonly imagebarFacade = 
    inject<IToolbarFacadeService<ImagebarViewModel>>(IMAGEBAR_FACADE);

  public session$: Observable<any> | undefined;

  ngOnInit() {
    this.inconRegistry.registerFontClassAlias('icomoon')

    this.handleRouteChange();

    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe(() => this.handleRouteChange());

      this.router.events
      .pipe(filter(e => e instanceof NavigationError))
      .subscribe(e => {
        const ev = e as NavigationError;
        console.group('NAV_ERROR');
        console.log('url:', ev.url);
        console.log('error:', ev.error);
        console.trace('NAV_ERROR trace'); // <-- shows who triggered it (often enough)
        console.groupEnd();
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
