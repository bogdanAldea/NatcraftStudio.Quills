// import { CommonModule } from '@angular/common';
// import { Component, inject } from '@angular/core';
// import { ActivatedRoute, Router, RouterModule } from '@angular/router';
// import { InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, IUpdatableToolbarFacadeService, DropdownItem, WidgetServiceBus } from '@nat/ui';
// import { CampaignProxy } from '../../proxies/campaign.proxy';
// import { combineLatest, map, switchMap } from 'rxjs';
// import { RouteParamStore, RoutingContextService } from '@nat/utils';


// @Component({
//   selector: 'nat-campaigns-detail-shell-page',
//   imports: [
//     CommonModule,
//     RouterModule
//   ],
//   templateUrl: './campaigns-detail-shell-page.html',
//   styleUrl: './campaigns-detail-shell-page.scss',
// })
// export class CampaignsDetailShellPage {
//   readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
//   readonly proxy = inject(CampaignProxy);
//   readonly dropdownWidgerBus = inject(WidgetServiceBus)
//   readonly router = inject(Router);
//   readonly route = inject(ActivatedRoute);
//   readonly routing = inject(RoutingContextService)
//   readonly store = inject(RouteParamStore);

//   campaigns: DropdownItem[] = []

//   ngOnInit() {
//     // this.proxy.getCampaigns(100, 1)
//     //   .pipe(
//     //     map(x => x.results.map(a => ({id: a.id, value: a.title})))
//     //   ).subscribe(a => {
//     //     this.campaigns = a;
//     //     this.infobarFacade.setModel({
//     //       widgets: [
//     //         new DropdownWidgetModel(
//     //           "campaignSelectorChannel",
//     //           this.campaigns,
//     //           this.store.campaignId()!
//     //         ),
//     //       ]

//     //     })
//     //   })

//     // this.dropdownWidgerBus.selected$('campaignSelectorChannel').subscribe(x => {
//     //   if (x) {
        
//     //   }
//     // })
//   }
// }

// src/app/features/campaigns/pages/campaigns-detail-shell-page/campaigns-detail-shell-page.ts
import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, IUpdatableToolbarFacadeService, DropdownItem, WidgetServiceBus } from '@nat/ui';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { map, filter, distinctUntilChanged } from 'rxjs';
import { RouteParamStore, RoutingContextService } from '@nat/utils';

@Component({
  selector: 'nat-campaigns-detail-shell-page',
  imports: [CommonModule, RouterModule],
  templateUrl: './campaigns-detail-shell-page.html',
  styleUrl: './campaigns-detail-shell-page.scss',
})
export class CampaignsDetailShellPage {
  readonly infobarFacade = inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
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
              'campaignSelectorChannel',
              this.campaigns,
              this.store.campaignId()!
            ),
          ]
        });
      });

    // When the user picks another campaign, update the URL to the same child route (e.g. 'edit')
    this.dropdownWidgerBus.selected$('campaignSelectorChannel').pipe(
      filter((i): i is DropdownItem => !!i && !!i.id),
      map(i => i.id),
      distinctUntilChanged()
    ).subscribe(newId => {
      const childSegment =
        this.route.firstChild?.snapshot.url[0]?.path
        ?? this.route.snapshot.firstChild?.routeConfig?.path
        ?? 'overview';

      // Navigate to /main/campaigns/:campaignId/<child>
      this.router.navigate(['../', newId, childSegment], {
        relativeTo: this.route.parent,   // parent is the ':campaignId' segment’s parent
        replaceUrl: true                 // optional: avoid polluting history
      });
    });
  }
}
