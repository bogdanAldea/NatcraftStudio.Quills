import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { InfobarService, QuickLinksWidget, NavigationalIconLink, DropdownWidget, DropdownField } from '@shared/natcraft-ui';

@Component({
  selector: 'app-campaign-detail-base-page',
  imports: [RouterModule],
  templateUrl: './campaign-detail-base-page.html',
  styleUrl: './campaign-detail-base-page.scss'
})
export class CampaignDetailBasePage {
  items = [{name: 'Pearls of Power'}]
  constructor(private infobar: InfobarService) {}

    ngOnInit(): void {
      this.infobar.addWidget({
        id: 'dropdownwidget',
        component: DropdownWidget,
        inputs: {
          items: this.items
        }
      })
    }

    ngOnDestroy() {
      this.infobar.clear();
    }
}
