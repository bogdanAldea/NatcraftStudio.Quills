import { Component } from '@angular/core';
import { Button, DropdownField, FieldTemplate } from '@shared/natcraft-ui';

@Component({
  selector: 'app-campaign-settings-step',
  imports: [
    Button,
    FieldTemplate, 
    DropdownField],
  templateUrl: './campaign-settings-step.html',
  styleUrl: './campaign-settings-step.scss'
})
export class CampaignSettingsStep {

}
