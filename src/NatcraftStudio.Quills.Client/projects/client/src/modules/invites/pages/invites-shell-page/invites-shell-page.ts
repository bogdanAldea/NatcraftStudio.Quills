import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { DropdownWidgetModel, DropdownItem, WidgetServiceBus, INFOBAR_FACADE, InfobarViewModel, IUpdatableToolbarFacadeService, QuickLinkWidgetModel, NavLinkContext, Link } from '@nat/ui';
import { RoutingContextService, RouteParamStore } from '@nat/utils';
import { map, filter, distinctUntilChanged } from 'rxjs';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';

@Component({
  selector: 'nat-invites-shell-page',
  imports: [
    RouterModule
  ],
  templateUrl: './invites-shell-page.html',
  styleUrl: './invites-shell-page.scss',
})
export class InvitesShellPage {
  private readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  readonly proxy = inject(CampaignProxy);
  readonly dropdownWidgerBus = inject(WidgetServiceBus<DropdownItem>);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService);
  readonly store = inject(RouteParamStore);

  campaigns: DropdownItem[] = [];

  ngOnInit() {
    this.proxy.getCampaigns(100, 1)
      .pipe(map(x => x.results.map(a => ({ id: a.id, value: a.title }))))
      .subscribe(items => {
        this.campaigns = items;
        this.infobarFacade.setModel({
          widgets: [
            new DropdownWidgetModel(
              WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL,
              this.store.campaignId()!,
              'Select Campaign',
              this.campaigns,
            ),

            new QuickLinkWidgetModel(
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
          ]
        });
      });

    this.dropdownWidgerBus.selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        filter((i): i is DropdownItem => !!i && !!i.id),
        map(i => i.id),
        distinctUntilChanged()
      ).subscribe(newId => {
        const childSegment =
          this.route.firstChild?.snapshot.url[0]?.path
          ?? this.route.snapshot.firstChild?.routeConfig?.path
          ?? '/invites/new';

        this.router.navigate(['../invites', childSegment], {
          relativeTo: this.route.parent,
          replaceUrl: true
        });
      });
  }
}
