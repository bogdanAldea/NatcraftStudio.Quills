import { Component, effect, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { IUpdatableToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, WidgetServiceBus, DropdownItem, AbstractLinkContext, BaseLinkOptions, DropdownWidgetModel, Link, NavLinkContext, QuickLinkWidgetModel } from '@nat/ui';
import { RouteParamStore } from '@nat/utils';
import { IUserFacade } from '../../../core/auth/facades/user.facade.abstract';
import { USER_FACADE } from '../../../core/auth/facades/user.facade.token';
import { CAMPAIGN_PROXY } from '../../../core/proxies/campaign-proxy/campaign-proxy.token';
import { LIBRARY_CAMPAIGN_PROXY } from '../../../core/proxies/library-proxy/library-proxy.token';
import { combineLatest, distinctUntilChanged, filter, map, Observable, switchMap, take } from 'rxjs';
import { toSignal } from '@angular/core/rxjs-interop';
import { UserContextModel } from '../../../core/auth/facades/user.facade.model';

type InitVm = { campaigns: DropdownItem[]; libraries: DropdownItem[], user: UserContextModel };

@Component({
  selector: 'nat-assets-shell',
  imports: [RouterModule],
  templateUrl: './assets-shell.html',
  styleUrl: './assets-shell.scss',
})
export class AssetsShell {
  private readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  private readonly widgetServiceBus = inject(WidgetServiceBus<DropdownItem>);
  private readonly campaignProxy = inject(CAMPAIGN_PROXY);
  private readonly campaignLibraryProxy = inject(LIBRARY_CAMPAIGN_PROXY);
  private readonly userFacade = inject<IUserFacade>(USER_FACADE);
  private readonly store = inject(RouteParamStore);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);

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

    private _setInforbarFacade(campaigns: DropdownItem[], libraries: DropdownItem[]) {
        this.infobarFacade.setModel({
          widgets: [
            new DropdownWidgetModel(
              WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL,
              this.store.campaignId()!,
              'Select Campaign',
              campaigns
            ),

            new QuickLinkWidgetModel(
              "assetsQuickLinksId",
              "Assets",
              [
                new NavLinkContext(new Link(), 'nav-link', { route: `` })
                .asQuickLink({
                  permissions: [0],
                  icon: "icon-add",
                  label: "New Asset",
                  description: "Send a new invite to user to join your campaign."
                }),

                new NavLinkContext(new Link(), 'nav-link', { route: `` })
                .asQuickLink({
                  permissions: [0],
                  icon: "icon-search",
                  label: "Search Assets",
                  description: "See all invites sent for this campaign."
                }),

                new NavLinkContext(new Link(), 'nav-link', { route: `` })
                .asQuickLink({
                  permissions: [0],
                  icon: "icon-bin",
                  label: "Archived",
                  description: "See all invites sent for this campaign."
                })
              ]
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
    
          new NavLinkContext(new Link(), "nav-link", { route: "delete" })
            .asDetailLink({
              permissions: [0],
              icon: "icon-settings",
              label: "Settings"
            })
        ]
      }
}
