import { Component, DestroyRef, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { INVITE_PROXY } from '../../../core/proxies/invite-proxy/invite-proxy.token';
import { IUpdatableToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, WidgetServiceBus, DropdownItem, DropdownWidgetModel, QuickLinkWidgetModel, Link, NavLinkContext } from '@nat/ui';
import { RoutingContextService, RouteParamStore } from '@nat/utils';
import { CampaignResponse, PagedCampaignResponse } from '../../../apis/game/campaigns';
import { CAMPAIGN_PROXY } from '../../../core/proxies/campaign-proxy/campaign-proxy.token';
import { distinctUntilChanged, filter, map, Observable, tap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'nat-invite-shell',
  imports: [
    CommonModule,
    RouterModule
  ],
  templateUrl: './invite-shell.html',
  styleUrl: './invite-shell.scss',
})
export class InviteShell {
  private readonly destroy = inject(DestroyRef);
  private readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  private readonly campaignProxy = inject(CAMPAIGN_PROXY);
  private readonly widgetServiceBus = inject(WidgetServiceBus<DropdownItem>);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly store = inject(RouteParamStore);

  data$: any;

  ngOnInit() {
    this.data$ = this.campaignProxy.getAllCampaigns().pipe(
      map((response: PagedCampaignResponse) => this._matToDropdownItems(response.results)),
      map((items: ReadonlyArray<DropdownItem>) => this._setInfobarFacadeModel(items))
    )

    // this._selectedCampaignId$()
    //   .subscribe(campaignId => {
    //     console.log('selected', campaignId)
    //     // child of the current route in the snapshot
    //     const child = this.route.snapshot.firstChild;
    //     const tailSegments = child
    //       ? child.url.map(s => s.path)   // UrlSegment[]
    //       : [];   
          
    //       console.log('tail seg', child)

    //     this.router.navigate(
    //       ['/main/campaigns', campaignId, ...tailSegments],
    //       { replaceUrl: true }
    //     );
    //   });
  }

  private _selectedCampaignId$(): Observable<string> {
    return this.widgetServiceBus.selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        takeUntilDestroyed(this.destroy),
        filter((dropdownItem): dropdownItem is DropdownItem => !!dropdownItem && !!dropdownItem.id),
        map(dropdownItem => dropdownItem.id),
        distinctUntilChanged()
      )
  }

  private _matToDropdownItems(campaigns: ReadonlyArray<CampaignResponse>): ReadonlyArray<DropdownItem> {
    return campaigns.map(campaign => ({ id: campaign.id, value: campaign.title }))
  }

  private _createCampaignDropdownWidget(campaigns: ReadonlyArray<DropdownItem>): DropdownWidgetModel {
    return  new DropdownWidgetModel(
      WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL,
      this.store.campaignId()!,
      'Select Campaign',
      campaigns as []
    )
  }

  private _setInfobarFacadeModel(campaigns: ReadonlyArray<DropdownItem>): void {
    this.infobarFacade.setModel({
      widgets: [
        this._createCampaignDropdownWidget(campaigns),
        this._createQuickLinksWidget()
      ]
    })
  }

  private _createQuickLinksWidget(): QuickLinkWidgetModel {
    return new QuickLinkWidgetModel(
      "invitesQuickLinksId",
      "Invites",
      [
        new NavLinkContext(new Link(), 'nav-link', { route: `main/campaigns/${this.store.campaignId()}/invites/new` })
          .asQuickLink({
            permissions: [0],
            icon: "icon-add",
            label: "New Invite",
            description: "Send a new invite to user to join your campaign."
          }),

        new NavLinkContext(new Link(), 'nav-link', { route: `main/campaigns/${this.store.campaignId()}/invites` })
          .asQuickLink({
            permissions: [0],
            icon: "icon-search",
            label: "Sent Invites",
            description: "See all invites sent for this campaign."
          })
      ]
    )
  }
}
