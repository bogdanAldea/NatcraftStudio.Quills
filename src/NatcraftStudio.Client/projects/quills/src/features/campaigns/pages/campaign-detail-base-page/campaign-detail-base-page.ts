import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { InfobarService, QuickLinksWidget, NavigationalIconLink } from '@shared/natcraft-ui';

@Component({
  selector: 'app-campaign-detail-base-page',
  imports: [RouterModule],
  templateUrl: './campaign-detail-base-page.html',
  styleUrl: './campaign-detail-base-page.scss'
})
export class CampaignDetailBasePage {
  constructor(private infobar: InfobarService) {}

    ngOnInit(): void {
      this.infobar.addWidget({
        id: 'quickLinks1',
        component: QuickLinksWidget,
        inputs: {
          links: [
            new NavigationalIconLink({
              id: '9ebc3e0a-6c4a-4bea-88de-41709e6d3910', 
              label: 'Campaign Selector', 
              icon: 'icon-search-outlined',
              route: 'main/campaigns', 
              description: 'Search through all the campaigns using filters.'
            }),
          ]
        }
      });
    }

    ngOnDestroy() {
      this.infobar.clear();
    }
}
