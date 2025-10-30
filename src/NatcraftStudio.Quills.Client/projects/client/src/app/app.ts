import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, ActivatedRouteSnapshot, Data, NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { Imagebar, IMAGEBAR_FACADE, ImagebarFacadeService, ImagebarViewModel, Infobar, INFOBAR_FACADE, InfobarFacadeService, InfobarViewModel, IToolbarFacadeService, NavigationSystemService, NavLinkContext, RouteContext, RouteParamStore, Sidebar, SIDEBAR_FACADE, SidebarFacadeService, SidebarViewModel, Spinner, Topbar, TOPBAR_FACADE, TopbarFacadeService, TopbarViewModel } from '@nat/ui';
import { filter } from 'rxjs';
import { SpinnerService } from '../../../ui-lib/src/lib/spinners/spinner/spinner.service';
import { CommonModule } from '@angular/common';
import { LinkGroupSet, sidebarLinkGroups } from './app.links';
import { MainGroupNavigationContext, CampaignGroupNavigationContext } from './app.contexts';

@Component({
  selector: 'nat-root',
  imports: [
    CommonModule,
    RouterOutlet, 
    Sidebar, 
    Imagebar, 
    Topbar, 
    Infobar, 
    Spinner],
  templateUrl: './app.html',
  styleUrl: './app.scss',
  providers: [
    Spinner,
    Sidebar,
    Imagebar,
    Topbar,
    Infobar,
    SidebarFacadeService,
    TopbarFacadeService,
    InfobarFacadeService,
    ImagebarFacadeService,
    { provide: SIDEBAR_FACADE, useExisting: SidebarFacadeService },
    { provide: TOPBAR_FACADE, useExisting:  TopbarFacadeService },
    { provide: INFOBAR_FACADE, useExisting: InfobarFacadeService },
    { provide: IMAGEBAR_FACADE, useExisting: ImagebarFacadeService }
  ]
})
export class App {
  protected readonly title = signal('client');

  protected spinnerService = inject(SpinnerService);

  private readonly sidebarFacade =
    inject<IToolbarFacadeService<SidebarViewModel>>(SIDEBAR_FACADE);

  private readonly topbarFacade =
    inject<IToolbarFacadeService<TopbarViewModel>>(TOPBAR_FACADE);

  // private readonly infobarFacade = 
  //   inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  private readonly imagebarFacade = 
    inject<IToolbarFacadeService<ImagebarViewModel>>(IMAGEBAR_FACADE);

  constructor(
    private router: Router, 
    private route: ActivatedRoute,
    private routeParams: RouteParamStore,
    private navigationSystem: NavigationSystemService
  ) {}

  ngOnInit() {
    this.handleRouteChange();

    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe(() => this.handleRouteChange());
  }

  private handleRouteChange() {
    const route = this.deepestRoute(this.route);

    const params = this.collectAllParams(this.route.snapshot);

    this._setRouteParamsToStore(params);

    const routeContext = this._getRouteContext(
      params, route.snapshot.data, this.router.url
    )

    this._setNavigationSystemContexts(routeContext);

    this._setSidebarFacadeModel();

    this._setTopbarFacadeModel();

    this._setPicturebarFacadeModel();
  }

  private deepestRoute(route: ActivatedRoute): ActivatedRoute {
    let current = route;
    while (current.firstChild) current = current.firstChild;
    return current;
  }

  private collectAllParams(snapshot: ActivatedRouteSnapshot): Record<string, any> {
    const allParams: Record<string, any> = {};

    let current: ActivatedRouteSnapshot | null = snapshot;
    while (current) {
      Object.assign(allParams, current.params);
      current = current.firstChild!;
    }

    return allParams;
  }

  private _setRouteParamsToStore(params: Record<string, any>) {
    this.routeParams.campaignId.set(params['campaignId'] ?? null);
    this.routeParams.characterId.set(params['characterId'] ?? null);
    this.routeParams.factionId.set(params['factionId'] ?? null);
  }

  private _getRouteContext(params: Record<string, any>, data: Data, url:string)
    : RouteContext {
    return {
      url: url,
      data: data,
      params: params,
      query: params
    }
  }

  private _setNavigationSystemContexts(routeContext: RouteContext): void {
    this.navigationSystem.clearContexts();
    this.navigationSystem.registerContext(new MainGroupNavigationContext(sidebarLinkGroups, LinkGroupSet.Main, routeContext));
    this.navigationSystem.registerContext(new CampaignGroupNavigationContext(sidebarLinkGroups, LinkGroupSet.Campaign, routeContext));

    console.log(this.navigationSystem.getNavigationGroups())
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

        NavLinkContext.createTopbarLinkContext(
          "icon-sign-out",
          { route: "main/settings" }
        ),
      ]
    })
    // this.topbarFacade.setModel({
    //   links: [
    //     NavigationalLink.createNotScoped(
    //       "ad72748f-566e-4dd3-a12f-706ad6ca233f",
    //       "icon-settings",
    //       "",
    //       "settings"
    //     ),

    //     NavigationalLink.createNotScoped(
    //       "2467357a-3ffe-45fe-a8c8-34552acd91e7",
    //       "icon-notifications",
    //       "",
    //       "notifications"
    //     ),

    //     new ExecutableLink(
    //       "22880e1d-45e7-4546-a6cd-9535d8355785",
    //       "icon-sign-out",
    //       "",
    //       () => console.log('executed logout')
    //     ),
    //   ]
    // });
  }

  private _setPicturebarFacadeModel() {
    this.imagebarFacade.setModel({
      shouldShow: false
    })    
  }
}
