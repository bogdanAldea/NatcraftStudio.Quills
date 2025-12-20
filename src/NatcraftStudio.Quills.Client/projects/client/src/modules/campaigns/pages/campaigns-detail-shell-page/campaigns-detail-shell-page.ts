import { CommonModule } from '@angular/common';
import { Component, effect, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { 
  InfobarViewModel, 
  INFOBAR_FACADE, 
  DropdownWidgetModel, 
  IUpdatableToolbarFacadeService,
  DropdownItem,
  WidgetServiceBus, 
  Explorebar, 
  ExplorebarViewModel, 
  EXPLOREBAR_FACADE, 
  IToolbarFacadeService, NavLinkContext, ExplorebarFacadeService, 
  Link,
  AbstractLinkContext,
  BaseLinkOptions} from '@nat/ui';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { map, filter, distinctUntilChanged, Observable, combineLatest, tap, forkJoin, switchMap, shareReplay, take } from 'rxjs';
import { RouteParamStore, RoutingContextService, UserViewModel } from '@nat/utils';
import { UserProxy } from '../../../../authentication/user.proxy';
import { toSignal } from '@angular/core/rxjs-interop';

type InitVm = { campaigns: DropdownItem[]; user: UserViewModel };

@Component({
  selector: 'nat-campaigns-detail-shell-page',
  imports: [
    CommonModule,
    RouterModule,
    Explorebar
],
  providers: [
    { provide: EXPLOREBAR_FACADE, useClass: ExplorebarFacadeService },
  ],
  templateUrl: './campaigns-detail-shell-page.html',
  styleUrl: './campaigns-detail-shell-page.scss',
})
export class CampaignsDetailShellPage {
  private readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  private readonly explorebarFacade = inject<IToolbarFacadeService<ExplorebarViewModel>>(EXPLOREBAR_FACADE);
  
  readonly proxy = inject(CampaignProxy);
  readonly userProxy = inject(UserProxy);
  readonly dropdownWidgerBus = inject(WidgetServiceBus<DropdownItem>);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService);
  readonly store = inject(RouteParamStore);

  campaigns: DropdownItem[] = [];

  data$: Observable<any> | undefined;

  constructor() {
    effect(() => {
      const vm = this.init();
      if (!vm) return;

      this._setInforbarFacade(vm.campaigns);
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

  private _setDetailLinks(user: UserViewModel) {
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

        new NavLinkContext(new Link(), "nav-link", { route: "delete" })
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

  private readonly campaigns$ = this.proxy.getAllCampaigns().pipe(
      map(response => response.results.map(c => ({ id: c.id, value: c.title } as DropdownItem)))
    );

  private readonly user$ = this.userProxy.getUserContext().pipe(
    take(1)
  );

  private readonly selected$ = this.dropdownWidgerBus
    .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
    .pipe(
      filter((dropdownItem): dropdownItem is DropdownItem => !!dropdownItem && !!dropdownItem.id),
      distinctUntilChanged((current, next) => current.id === next.id)
  );

  readonly init = toSignal<InitVm | null>(
    combineLatest([this.campaigns$, this.user$]).pipe(
      map(([campaigns, user]) => ({ campaigns, user }))
    ),
    { initialValue: null }
  );

  private _setInforbarFacade(campaigns: DropdownItem[]) {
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
              this.store.campaignId()!,
              'Select Library',
              [],
            ),
          ]
        });
  }

  readonly selected = toSignal<DropdownItem | null>(
    this.selected$,
    { initialValue: null }
  );
}
