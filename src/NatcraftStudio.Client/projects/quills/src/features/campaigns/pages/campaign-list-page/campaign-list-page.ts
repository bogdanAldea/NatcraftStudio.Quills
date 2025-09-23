import { Component } from '@angular/core';
import { CampaignProxy } from '../../proxy/campaign.proxy';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';
import { PagedCampaignDto } from '@shared/natcraft-auth';
import { Button } from '@shared/natcraft-ui';

@Component({
  selector: 'app-campaign-list-page',
  imports: [CommonModule, Button],
  templateUrl: './campaign-list-page.html',
  styleUrl: './campaign-list-page.scss',
})
export class CampaignListPage {
  pagedCampaigns: Observable<PagedCampaignDto> | undefined;

  constructor(private campaignProxy: CampaignProxy) {}

  ngOnInit() {
    this.pagedCampaigns = this.campaignProxy.getCampaignsForPlayer();
  }
}
