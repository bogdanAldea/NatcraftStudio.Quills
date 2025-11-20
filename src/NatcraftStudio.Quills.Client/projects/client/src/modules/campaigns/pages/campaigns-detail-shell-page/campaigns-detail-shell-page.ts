import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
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
  Link} from '@nat/ui';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { map, filter, distinctUntilChanged } from 'rxjs';
import { RouteParamStore, RoutingContextService } from '@nat/utils';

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

            new DropdownWidgetModel(
              'librarySelectorChannel',
              this.store.campaignId()!,
              'Select Library',
              [],
            ),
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
        ?? 'overview';

      this.router.navigate(['../', newId, childSegment], {
        relativeTo: this.route.parent,   
        replaceUrl: true                 
      });
    });

    this.explorebarFacade.setModel({
      links: [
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
            permissions: [0, 1],
            icon: "icon-settings",
            label: "Settings"
          })
      ]
    })
  }
}
