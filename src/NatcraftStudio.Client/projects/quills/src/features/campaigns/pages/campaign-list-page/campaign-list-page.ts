import { Component, OnInit } from '@angular/core';
import { NavigationalIconLink, QuickLinksWidget } from '@shared/natcraft-ui';
import { InfobarService } from '../../../../../../shared/natcraft-ui/src/lib/toolbars/infobar/infobar.service';

@Component({
  selector: 'app-campaign-list-page',
  imports: [],
  templateUrl: './campaign-list-page.html',
  styleUrl: './campaign-list-page.scss'
})
export class CampaignListPage {
  // constructor(private infobar: InfobarService) {}

  // ngOnInit(): void {
  //   this.infobar.addWidget({
  //     id: 'quickLinks1',
  //     component: QuickLinksWidget,
  //     inputs: {
  //       links: [
  //         new NavigationalIconLink({
  //           id: '9ebc3e0a-6c4a-4bea-88de-41709e6d3910', 
  //           label: 'Search Campaign', 
  //           icon: 'icon-search-outlined',
  //           route: 'main/campaigns', 
  //           description: 'Search through all the campaigns using filters.'
  //         }),

  //         new NavigationalIconLink({
  //           id: 'fcdfe8f8-3226-4958-bce0-63f45be61c6a', 
  //           label: 'New Campaign', 
  //           icon: 'icon-add-outlined', 
  //           route: 'main/campaigns/new', 
  //           description: 'Start creating a new campaign for your players.'
  //         }),
  //         new NavigationalIconLink({
  //           id: 'cb636579-2113-4f94-a5e2-288560676a42', 
  //           label: 'Deleted Campaigns', 
  //           icon: 'icon-trash-outlined', 
  //           route: '', 
  //           description: 'See all deleted campaigns and choose to restore them or permanently delete them.'
  //         })
  //       ]
  //     }
  //   });
  // }

  // ngOnDestroy() {
  //   this.infobar.clear();
  // }
}
