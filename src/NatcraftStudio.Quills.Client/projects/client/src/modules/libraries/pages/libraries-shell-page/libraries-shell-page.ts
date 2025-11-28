import { Component, DestroyRef, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { IUpdatableToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, DropdownItem, WidgetServiceBus, DropdownWidgetModel, Link, NavLinkContext, QuickLinkWidgetModel } from '@nat/ui';
import { RoutingContextService, RouteParamStore } from '@nat/utils';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';
import { map, filter, distinctUntilChanged } from 'rxjs';
import { CampaignResponse } from '../../../../apis/game/campaigns';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  selector: 'nat-libraries-shell-page',
  imports: [
    RouterModule
  ],
  templateUrl: './libraries-shell-page.html',
  styleUrl: './libraries-shell-page.scss',
})
export class LibrariesShellPage {
  private readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE)
  readonly proxy = inject(CampaignProxy);
  readonly dropdownWidgerBus = inject(WidgetServiceBus<DropdownItem>);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService);
  readonly store = inject(RouteParamStore);
  readonly destroy = inject(DestroyRef);

  ngOnInit() {
    this.proxy.getAllCampaigns()
      .pipe(
        map(response => this._matToDropdownItems(response.results)),
        takeUntilDestroyed(this.destroy)
      )
      .subscribe(items => {
        this.infobarFacade.setModel({
          widgets: [
            new DropdownWidgetModel(
              WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL,
              this.store.campaignId()!,
              'Select Campaign',
              items as []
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
        filter((dropdownItem): dropdownItem is DropdownItem => !!dropdownItem && !!dropdownItem.id),
        map(dropdownItem => dropdownItem.id),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroy)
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

  private _matToDropdownItems(campaigns: ReadonlyArray<CampaignResponse>): ReadonlyArray<DropdownItem> {
    return campaigns.map(campaign => ({ id: campaign.id, value: campaign.title }))
  }
}
