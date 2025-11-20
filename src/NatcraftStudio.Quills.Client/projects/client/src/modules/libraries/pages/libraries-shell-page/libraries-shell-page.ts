import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { IUpdatableToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, DropdownItem, WidgetServiceBus, DropdownWidgetModel, Link, NavLinkContext, QuickLinkWidgetModel } from '@nat/ui';
import { RoutingContextService, RouteParamStore } from '@nat/utils';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';
import { map, filter, distinctUntilChanged } from 'rxjs';

@Component({
  selector: 'nat-libraries-shell-page',
  imports: [
    RouterModule
  ],
  templateUrl: './libraries-shell-page.html',
  styleUrl: './libraries-shell-page.scss',
})
export class LibrariesShellPage {
  private readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  private campaigns: DropdownItem[] = [];

  readonly proxy = inject(CampaignProxy);
  readonly dropdownWidgerBus = inject(WidgetServiceBus<DropdownItem>);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService);
  readonly store = inject(RouteParamStore);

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
                "librariesQuickLinksId",
                "Libraries",
                [
                  new NavLinkContext(new Link(), 'nav-link', { route: `main/campaigns/${this.store.campaignId()}/libraries/new` })
                    .asQuickLink({
                      permissions: [0],
                      icon: "icon-add",
                      label: "New Library",
                      description: "Send a new invite to user to join your campaign."
                    }),
                  
                  new NavLinkContext(new Link(), 'nav-link', { route: `main/campaigns/${this.store.campaignId()}/libraries` })
                    .asQuickLink({
                      permissions: [0],
                      icon: "icon-search",
                      label: "View Libraries",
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
            ?? '/libraries/new';
  
          this.router.navigate(['../libraries', childSegment], {
            relativeTo: this.route.parent,
            replaceUrl: true
          });
        });
    }
}
