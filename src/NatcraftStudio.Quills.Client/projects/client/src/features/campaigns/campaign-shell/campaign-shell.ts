import { CommonModule } from '@angular/common';
import { Component, effect, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AbstractLinkContext, BaseLinkOptions, DropdownItem, DropdownWidgetModel, Explorebar, EXPLOREBAR_FACADE, ExplorebarFacadeService, ExplorebarViewModel, INFOBAR_FACADE, InfobarViewModel, IToolbarFacadeService, IUpdatableToolbarFacadeService, Link, NavLinkContext, QuickLinkWidgetModel, WidgetServiceBus } from '@nat/ui';
import { IUserFacade } from '../../../core/auth/facades/user.facade.abstract';
import { USER_FACADE } from '../../../core/auth/facades/user.facade.token';
import { RouteParamStore, RoutingContextService, UserViewModel } from '@nat/utils';
import { UserContextModel } from '../../../core/auth/facades/user.facade.model';
import { combineLatest, distinctUntilChanged, filter, map, Observable, switchMap, take, tap } from 'rxjs';
import { CampaignListGroupNavigationContext } from '../__shared/links/campaigns-shell/campaign-list.context';
import { CampaignListLinkGroup } from '../__shared/links/campaigns-shell/campaign-list.links';
import { CAMPAIGN_PROXY } from '../../../core/proxies/campaign-proxy/campaign-proxy.token';
import { toSignal } from '@angular/core/rxjs-interop';
import { LIBRARY_CAMPAIGN_PROXY } from '../../../core/proxies/library-proxy/library-proxy.token';

type InitVm = { campaigns: DropdownItem[]; libraries: DropdownItem[], user: UserContextModel };

@Component({
  selector: 'nat-campaign-shell',
  imports: [
    CommonModule,
    RouterModule,
    
    Explorebar
  ],
  providers: [
    RoutingContextService,
    { provide: EXPLOREBAR_FACADE, useClass: ExplorebarFacadeService },
  ],
  templateUrl: './campaign-shell.html',
  styleUrl: './campaign-shell.scss',
})
export class CampaignShell {
  private readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  private readonly explorebarFacade = inject<IToolbarFacadeService<ExplorebarViewModel>>(EXPLOREBAR_FACADE);
  private readonly widgetServiceBus = inject(WidgetServiceBus<DropdownItem>);
  private readonly campaignProxy = inject(CAMPAIGN_PROXY);
  private readonly campaignLibraryProxy = inject(LIBRARY_CAMPAIGN_PROXY);
  private readonly userFacade = inject<IUserFacade>(USER_FACADE);
  private readonly store = inject(RouteParamStore);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);

  campaigns: DropdownItem[] = [];

  data$: Observable<any> | undefined;

  constructor() {
    effect(() => {
      const vm = this.init();
      if (!vm) return;

      this._setInforbarFacade(vm.campaigns, vm.libraries);
      this._setDetailLinks(vm.user);
    });

    effect(() => {
      const vm = this.init();
      const selected = this.selected();
      if (!vm || !selected) return;

      this._updateSelectedUrl(selected);
    });
  }

  private _updateSelectedUrl(selected: DropdownItem) {
    const selectedId = selected.id;

    const childSegment =
        this.route.firstChild?.snapshot.url[0]?.path
        ?? this.route.snapshot.firstChild?.routeConfig?.path
        ?? 'overview';

      this.router.navigate(['../', selectedId, childSegment], {
        relativeTo: this.route.parent,   
        replaceUrl: true                 
      });
  }

  private readonly selected$ = this.widgetServiceBus
      .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        filter((dropdownItem): dropdownItem is DropdownItem => !!dropdownItem && !!dropdownItem.id),
        distinctUntilChanged((current, next) => current.id === next.id)
    );

  readonly selected = toSignal<DropdownItem | null>(
    this.selected$,
    { initialValue: null }
  );

  private readonly campaignId$ = this.route.paramMap.pipe(
    map(p => p.get('campaignId')),
    filter((id): id is string => !!id),
    distinctUntilChanged()
  );

  private readonly campaigns$ = this.campaignProxy.getAllCampaigns().pipe(
      map(response => response.results.map(c => ({ id: c.id, value: c.title } as DropdownItem)))
    );

  private readonly libraries$ = this.campaignId$.pipe(
    switchMap(campaignId => this.campaignLibraryProxy.getLibraries(campaignId, 0, 0)),
    map(r => r.results.map(x => ({ id: x.id, value: x.name } as DropdownItem)))
  );

  private readonly user$ = this.userFacade.getUserContext().pipe(
    take(1)
  );

  readonly init = toSignal<InitVm | null>(
    combineLatest([this.campaigns$, this.libraries$, this.user$]).pipe(
      map(([campaigns, libraries, user]) => ({ campaigns, libraries, user }))
    ),
    { initialValue: null }
  );

  private getData() {
    const campaigns$ = this.campaignProxy.getAllCampaigns().pipe(
      map(response => response.results.map(c => ({ id: c.id, value: c.title } as DropdownItem)))
    );

    const user$ = this.userFacade.getUserContext().pipe(
        take(1)
      );

    return combineLatest([campaigns$, user$]).pipe(
      map(([campaigns, user]) => ({ campaigns, user }))
    )
  }

  private _setInforbarFacade(campaigns: DropdownItem[], libraries: DropdownItem[]) {
    this.infobarFacade.setModel({
      widgets: [
        new DropdownWidgetModel(
          WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL,
          this.store.campaignId()!,
          'Select Campaign',
          campaigns
        ),

        new DropdownWidgetModel(
          WidgetServiceBus.LIBRARY_SELECTOR_CHANNEL,
          libraries[0].id,
          'Select Library',
          libraries
        ),
      ]
    });
  }

  private _setDetailLinks(user: UserContextModel) {
    const detailLinks = [
      new NavLinkContext(new Link(), "nav-link", { route: "overview" })
        .asDetailLink({
          permissions: [0, 1],
          icon: "icon-overview",
          label: "Overview"
        }),

      new NavLinkContext(new Link(), "nav-link", { route: "edit" })
        .asDetailLink({
          permissions: [0],
          icon: "icon-edit",
          label: "Edit"
        }),

      new NavLinkContext(new Link(), "nav-link", { route: "settings" })
        .asDetailLink({
          permissions: [0],
          icon: "icon-settings",
          label: "Settings"
        })
    ]

    const member = user.members
      .find(member => member.campaignId === this.store.campaignId())

    const filteredLinks = detailLinks
      .filter((link: AbstractLinkContext<BaseLinkOptions>) => link.baseModel.permissions.value?.some(permission => permission === member?.memberRole.value))

    this.explorebarFacade.setModel({
      links: filteredLinks
    })
  }
}
