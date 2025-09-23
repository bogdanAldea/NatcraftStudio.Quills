import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Button } from '@shared/natcraft-ui';

@Component({
  selector: 'app-campaign-submit-step',
  imports: [
    CommonModule,
    Button
  ],
  templateUrl: './campaign-submit-step.html',
  styleUrl: './campaign-submit-step.scss'
})
export class CampaignSubmitStep {

}
