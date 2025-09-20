import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, ActivatedRouteSnapshot, Data, NavigationEnd, Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { IToolbarFacadeService, ISidebarViewModel, SIDEBAR_FACADE, ITopbarViewModel, TOPBAR_FACADE, IPicturebarViewModel, PICTUREBAR_FACADE, RouteParamStore, ExecutableLink, NavigationSystemService, RouteContext, NavigationalIconLink, ILinkGroup, ILink, LinkResult, Spinner, SpinnerService, FieldTemplate, InputField, DropdownField } from '@shared/natcraft-ui';
import { SystemApps } from '@shared/natcraft-util';
import { filter } from 'rxjs';
import { CampaignNavigationContext, MainNavigationContext } from '../config/quills.contexts';
import { AuthenticationManagerService } from '@shared/natcraft-auth';
import { FormGroup, FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Matcher } from './app.matchers';

@Component({
  selector: 'app-root',
  imports: [CommonModule, RouterModule, FieldTemplate, InputField, ReactiveFormsModule, DropdownField],
  templateUrl: './app.html',
  styleUrl: './app.scss',

})
export class App {
  protected readonly title = signal('quills');

  private spinner = inject(SpinnerService);

  private readonly sidebarFacade =
    inject<IToolbarFacadeService<ISidebarViewModel>>(SIDEBAR_FACADE);

  private readonly topbarFacade =
    inject<IToolbarFacadeService<ITopbarViewModel>>(TOPBAR_FACADE);

  private readonly picturebarFacade = 
    inject<IToolbarFacadeService<IPicturebarViewModel>>(PICTUREBAR_FACADE);

  constructor(
    private router: Router, 
    private route: ActivatedRoute,
    private routeParams: RouteParamStore,
    private navigationSystem: NavigationSystemService,
    private authenticationService: AuthenticationManagerService) {}

  ngOnInit() {
    this.spinner.hide();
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
    this.navigationSystem.registerContext(new MainNavigationContext(routeContext));
    this.navigationSystem.registerContext(new CampaignNavigationContext(routeContext));
  }

  private _setSidebarFacadeModel() {
    this.sidebarFacade.setModel({
      systemApp: SystemApps.Quills,
      linkGroups: this.navigationSystem.getNavigationGroups(),
      footerLink: new ExecutableLink({
        id: "",
        icon: "icon-main-menu", 
        label: "", 
        action: () => console.log("executed")})
    })
  }

  private _setTopbarFacadeModel() {
    this.topbarFacade.setModel({
      systemApp: SystemApps.Quills,
      breadCrumbs: [],
      genericLinks: [
        new NavigationalIconLink({id: "ad72748f-566e-4dd3-a12f-706ad6ca233f", label: "", route: "", icon: "icon-settings-outlined"}),
        new NavigationalIconLink({id:"2467357a-3ffe-45fe-a8c8-34552acd91e7", label: "", route: "", icon: "icon-notifications-outlined"}),
        new ExecutableLink({id: "22880e1d-45e7-4546-a6cd-9535d8355785", label: "", icon: "icon-signout-outlined", action: () => this.authenticationService.signOut()})
      ],
      account: this.authenticationService.verifiedAccount,
    });
  }

  private _setPicturebarFacadeModel() {
    this.picturebarFacade.setModel({
      shouldShow: false
    })    
  }
 
}