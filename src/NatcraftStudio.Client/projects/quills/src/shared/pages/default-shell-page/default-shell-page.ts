import { Component } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { InfobarService, QuickLinksWidget, NavigationalIconLink } from '@shared/natcraft-ui';

@Component({
  selector: 'app-default-shell-page',
  imports: [RouterModule],
  templateUrl: './default-shell-page.html',
  styleUrl: './default-shell-page.scss'
})
export class DefaultShellPage {
  constructor(private infobar: InfobarService) {}

  ngOnInit(): void {
    this.infobar.addWidget({
      id: 'quickLinks1',
      component: QuickLinksWidget,
      inputs: {
        links: [
          new NavigationalIconLink({
            id: '9ebc3e0a-6c4a-4bea-88de-41709e6d3910', 
            label: 'Search Campaign', 
            icon: 'icon-search-outlined',
            route: 'main/campaigns', 
            description: 'Search through all the campaigns using filters.'
          }),

          new NavigationalIconLink({
            id: 'fcdfe8f8-3226-4958-bce0-63f45be61c6a', 
            label: 'New Campaign', 
            icon: 'icon-add-outlined', 
            route: 'main/campaigns/new', 
            description: 'Start creating a new campaign for your players.'
          }),
          new NavigationalIconLink({
            id: 'cb636579-2113-4f94-a5e2-288560676a42', 
            label: 'Deleted Campaigns', 
            icon: 'icon-trash-outlined', 
            route: 'main/campaigns/deleted', 
            description: 'See all deleted campaigns and choose to restore them or permanently delete them.'
          })
        ]
      }
    });
  }

  ngOnDestroy() {
    this.infobar.clear();
  }
}
