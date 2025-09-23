import { Component } from '@angular/core';
import { InfobarService, QuickLinksWidget, NavigationalIconLink } from '@shared/natcraft-ui';
import { CampaignProfileStep } from '../../components/campaign-profile-step/campaign-profile-step';
import { CampaignPictureStep } from '../../components/campaign-picture-step/campaign-picture-step';
import { CampaignSettingsStep } from '../../components/campaign-settings-step/campaign-settings-step';
import { CampaignSubmitStep } from '../../components/campaign-submit-step/campaign-submit-step';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-campaign-add-edit-page',
  imports: [
    CommonModule,
    CampaignProfileStep,
    CampaignPictureStep,
    CampaignSettingsStep,
    CampaignSubmitStep
  ],
  templateUrl: './campaign-add-edit-page.html',
  styleUrl: './campaign-add-edit-page.scss'
})
export class CampaignAddEditPage {

}
