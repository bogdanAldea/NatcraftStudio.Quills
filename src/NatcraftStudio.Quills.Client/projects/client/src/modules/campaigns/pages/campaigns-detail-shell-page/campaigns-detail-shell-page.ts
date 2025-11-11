import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, IUpdatableToolbarFacadeService, DropdownItem, WidgetServiceBus } from '@nat/ui';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { map } from 'rxjs';


@Component({
  selector: 'nat-campaigns-detail-shell-page',
  imports: [
    CommonModule,
    RouterModule
  ],
  templateUrl: './campaigns-detail-shell-page.html',
  styleUrl: './campaigns-detail-shell-page.scss',
})
export class CampaignsDetailShellPage {
  readonly infobarFacade = 
        inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  readonly proxy = inject(CampaignProxy);
  readonly dropdownWidgerBus = inject(WidgetServiceBus)

  campaigns: DropdownItem[] = []

  ngOnInit() {
    this.proxy.getCampaigns(100, 1)
      .pipe(
        map(x => x.results.map(a => ({id: a.id, value: a.title})))
      ).subscribe(a => {
        this.campaigns = a;
        this.infobarFacade.setModel({
          widgets: [
            new DropdownWidgetModel(
              "campaignSelectorChannel",
              this.campaigns
            ),
          ]
        })
      })

    this.dropdownWidgerBus.selected$('campaignSelectorChannel').subscribe(x => {
      if (x) {
        this.proxy.getCampaignById(x.id).subscribe(x => console.log('fetched campaign', x))
      }
    })
  }
}
