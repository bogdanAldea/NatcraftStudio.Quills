import { Component, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { DelegateLinkContext, Explorebar, EXPLOREBAR_FACADE, ExplorebarFacadeService, Imagebar, IMAGEBAR_FACADE, ImagebarFacadeService, ImagebarViewModel, Infobar, INFOBAR_FACADE, InfobarFacadeService, IToolbarFacadeService, NavigationSystemService, NavLinkContext, Sidebar, SIDEBAR_FACADE, SidebarFacadeService, SidebarViewModel, Spinner, Topbar, TOPBAR_FACADE, TopbarFacadeService, TopbarViewModel } from '@nat/ui';
import { filter } from 'rxjs';
import { SpinnerService } from '../../../ui-lib/src/lib/spinners/spinner/spinner.service';
import { CommonModule } from '@angular/common';
import { LinkGroupSet, sidebarLinkGroups } from './app.links';
import { MainGroupNavigationContext, CampaignGroupNavigationContext } from './app.contexts';
import { RouteContext, RoutingContextService } from '@nat/utils';
import { CAMPAIGN_API_BASE_URL } from '../apis/game/campaigns';
import { environment } from '../environments/environment.development';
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
    { provide: SIDEBAR_FACADE, useExisting: SidebarFacadeService },
    { provide: TOPBAR_FACADE, useExisting:  TopbarFacadeService },
    { provide: INFOBAR_FACADE, useExisting: InfobarFacadeService },
    { provide: IMAGEBAR_FACADE, useExisting: ImagebarFacadeService },
    { provide: EXPLOREBAR_FACADE, useClass: ExplorebarFacadeService },
    { provide: CAMPAIGN_API_BASE_URL, useValue: environment.apiUrl },
    { provide: PLAYER_API_BASE_URL, useValue: environment.apiUrl },
    { provide: STORY_API_BASE_URL, useValue: environment.apiUrl },
    { provide: MAP_API_BASE_URL, useValue: environment.apiUrl },
    { provide: LIBRARY_API_BASE_URL, useValue: environment.apiUrl }
  ]
})
export class App {
  protected readonly title = signal('client');
  protected spinnerService = inject(SpinnerService);

  public readonly authManagement = inject(AuthenticationService);

  private inconRegistry = inject(MatIconRegistry);

  private readonly sidebarFacade =
    inject<IToolbarFacadeService<SidebarViewModel>>(SIDEBAR_FACADE);

  private readonly topbarFacade =
    inject<IToolbarFacadeService<TopbarViewModel>>(TOPBAR_FACADE);

  private readonly imagebarFacade = 
    inject<IToolbarFacadeService<ImagebarViewModel>>(IMAGEBAR_FACADE);

  private readonly auth = inject(AuthenticationService);

  constructor(
    private router: Router,
    private routingContextService: RoutingContextService,
    private navigationSystem: NavigationSystemService
  ) {}

  ngOnInit() {
    this.inconRegistry.registerFontClassAlias('icomoon')

    this.handleRouteChange();

    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe(() => this.handleRouteChange());
  }

  private handleRouteChange() {
    this.routingContextService.deepestRoute();
    const params = this.routingContextService.collectParams();
    const routeContext = this.routingContextService.getRouteContext(params);
    this.routingContextService.setParamsToStore(params);
    this.routingContextService.setDataToStore();

    this._setNavigationSystemContexts(routeContext);
    this._setSidebarFacadeModel();
    this._setTopbarFacadeModel();
    this._setPicturebarFacadeModel();
  }

  private _setNavigationSystemContexts(routeContext: RouteContext): void {
    this.navigationSystem.clearContexts();
    this.navigationSystem.registerContext(new MainGroupNavigationContext(sidebarLinkGroups, LinkGroupSet.Main, routeContext));
    this.navigationSystem.registerContext(new CampaignGroupNavigationContext(sidebarLinkGroups, LinkGroupSet.Campaign, routeContext));
  }

  private _setSidebarFacadeModel() {
    this.sidebarFacade.setModel({
      groups: this.navigationSystem.getNavigationGroups()
    })
  }

  private _setTopbarFacadeModel() {
    this.topbarFacade.setModel({
      links: [
        NavLinkContext.createTopbarLinkContext(
          "icon-notifications",
          { route: "main/notifications" }
        ),

        NavLinkContext.createTopbarLinkContext(
          "icon-settings",
          { route: "main/settings" }
        ),

        DelegateLinkContext.createTopbarLinkContext(
          "icon-sign-out",
          { delegate: () => this.auth.signout() }
        ),
      ]
    })
  }

  private _setPicturebarFacadeModel() {
    this.imagebarFacade.setModel({
      shouldShow: false
    })    
  }
}
