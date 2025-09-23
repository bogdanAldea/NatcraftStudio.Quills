import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Button, FieldTemplate, PictureField } from '@shared/natcraft-ui';

@Component({
  selector: 'app-campaign-picture-step',
  imports: [
    CommonModule,
    FieldTemplate,
    PictureField,
    Button
  ],
  templateUrl: './campaign-picture-step.html',
  styleUrl: './campaign-picture-step.scss'
})
export class CampaignPictureStep {

}
