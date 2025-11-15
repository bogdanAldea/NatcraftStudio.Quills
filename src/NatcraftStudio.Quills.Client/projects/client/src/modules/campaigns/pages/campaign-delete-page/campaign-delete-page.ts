import { Component, inject } from '@angular/core';
import { DropdownItem, WidgetServiceBus } from '@nat/ui';
import { distinctUntilChanged, filter, map, Observable, switchMap } from 'rxjs';
import { CampaignResponse } from '../../../../apis/game/campaigns';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { CommonModule } from '@angular/common';
import { MatButton } from '@angular/material/button';

@Component({
  selector: 'nat-campaign-delete-page',
  imports: [
    CommonModule,

    MatButton
  ],
  templateUrl: './campaign-delete-page.html',
  styleUrl: './campaign-delete-page.scss',
})
export class CampaignDeletePage {
  readonly dropdownWidgerBus = inject(WidgetServiceBus);
  readonly proxy = inject(CampaignProxy);

  selectedCampaign$: Observable<CampaignResponse> | undefined;

  ngOnInit() {
    const selectedCampaignId$ = this.dropdownWidgerBus
    .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        filter((campaign: DropdownItem) => !!campaign && !!campaign.id),
        map((campaign: DropdownItem) => campaign.id),
        distinctUntilChanged()
      );

    this.selectedCampaign$ = selectedCampaignId$.pipe(
      switchMap((campaignId: string) => this.proxy.getCampaignById(campaignId))
    );
  }
}
