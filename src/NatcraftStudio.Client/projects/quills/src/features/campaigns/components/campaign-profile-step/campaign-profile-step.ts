import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { Button, FieldTemplate, InputField } from '@shared/natcraft-ui';

@Component({
  selector: 'app-campaign-profile-step',
  imports: [
    ReactiveFormsModule,
    CommonModule,
    FieldTemplate,
    InputField,
    Button
  ],
  templateUrl: './campaign-profile-step.html',
  styleUrl: './campaign-profile-step.scss'
})
export class CampaignProfileStep {

}
