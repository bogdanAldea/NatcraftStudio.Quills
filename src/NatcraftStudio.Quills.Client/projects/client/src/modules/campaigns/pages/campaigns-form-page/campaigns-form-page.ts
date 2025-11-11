import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { PictureField, CommaSeparatedInputDirective, SnackbarService } from '@nat/ui';
import { CampaignRequirementResponse } from '../../../../apis/game/campaigns';
import { CampaignForm } from '../../forms/campaigns.forms';
import { Observable, tap } from 'rxjs';
import { CommonModule } from '@angular/common';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'nat-campaigns-form-page',
  imports: [
    CommonModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatSelectModule,
    MatCheckboxModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatDividerModule,
    PictureField,
    CommaSeparatedInputDirective
  ],
  providers: [
    CampaignProxy, 
    SnackbarService
  ],
  templateUrl: './campaigns-form-page.html',
  styleUrl: './campaigns-form-page.scss',
})
export class CampaignsFormPage {
  proxy = inject(CampaignProxy);
  snackbar = inject(SnackbarService);
  router = inject(Router);
  route = inject(ActivatedRoute);

  form: CampaignForm | undefined;
  data: Observable<CampaignRequirementResponse> | undefined;
  modes: any[] = [];
  publications: any[] = [];

  ngOnInit() {
    this.data = this.proxy.getCampaignRequirements()
      .pipe(
        tap(x => this.form = new CampaignForm(x)),
        tap(x => this.modes = x.modeRequirement.options),
        tap(x => this.publications = x.publicationRequirement.options)
      )
  }

  hasUnsavedChanges(): boolean {
    return true;
  }

  submit() {
    if (this.form) {
      const request = this.form?.toRequest;
      this.proxy.createCampaign(request).subscribe({
        next: (x) => {
          console.log('next', x)
          this.snackbar.notify("Campaign Created Successfully");
          this.router.navigate(['..'], { relativeTo: this.route });
        },
        error: () => {
          this.snackbar.notify("Something went wrong.")
        }
      })
    }

    else
    throw new Error("Error: Campaign form does not exist.")
  }
}
