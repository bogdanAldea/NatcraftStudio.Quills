import { Component, inject } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import {MatFormFieldModule} from '@angular/material/form-field';
import {MatIconModule} from '@angular/material/icon';
import {MatInputModule} from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { PictureField } from '@nat/ui';
import { CampaignApiClient } from '../../../../apis/game/campaigns';
import { CampaignForm } from '../../forms/campaigns.forms';

@Component({
  selector: 'nat-campaigns-form-page',
  imports: [
    MatFormFieldModule, 
    MatInputModule, 
    MatIconModule, 
    MatSelectModule, 
    MatCheckboxModule, 
    ReactiveFormsModule,
    MatButtonModule,
    MatDividerModule,
    PictureField,
  ],
  templateUrl: './campaigns-form-page.html',
  styleUrl: './campaigns-form-page.scss',
})
export class CampaignsFormPage {
  toppings = new FormControl('');
  toppingList: string[] = ['Extra cheese', 'Mushroom', 'Onion', 'Pepperoni', 'Sausage', 'Tomato'];

  client = inject(CampaignApiClient);
  form: CampaignForm | undefined;

  ngOnInit() {
    this.client.getCampaignRequirementsEndpoint()
      .subscribe(data => this.form = new CampaignForm(data))

      this.form?.valueChanges.subscribe(x => console.log(x))
  }

  hasUnsavedChanges(): boolean {
    return true;
  }
}
