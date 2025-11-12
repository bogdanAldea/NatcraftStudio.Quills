import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { PictureField, CommaSeparatedInputDirective, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { CampaignRequirementResponse } from '../../../../apis/game/campaigns';
import { CampaignForm } from '../../forms/campaigns.forms';
import { Observable, switchMap, tap } from 'rxjs';
import { CommonModule } from '@angular/common';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { ActivatedRoute, Router } from '@angular/router';
import { RouteContext, RouteDataStore, RouteParamStore, RoutingContextService } from '@nat/utils';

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
    RoutingContextService,
    SnackbarService
  ],
  templateUrl: './campaigns-form-page.html',
  styleUrl: './campaigns-form-page.scss',
})
export class CampaignsFormPage {
  readonly proxy = inject(CampaignProxy);
  readonly snackbar = inject(SnackbarService);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService)
  readonly dropdownWidgerBus = inject(WidgetServiceBus)
  readonly params = inject(RouteParamStore);
  readonly dataStore = inject(RouteDataStore);

  routeContext!: RouteContext;
  form: CampaignForm | undefined;
  data: Observable<CampaignRequirementResponse> | undefined;
  modes: any[] = [];
  publications: any[] = [];

  ngOnInit() {
    this.routeContext = this.routing.getRouteContext();

    if (this.routeContext.data['isEditMode']) {
      this.data = this.dropdownWidgerBus
        .selected$('campaignSelectorChannel')
        .pipe(
          switchMap(x => this.proxy.getCampaignRequirements(x?.id ?? '')),
          tap(req => {
            this.form = new CampaignForm(req);
            this.modes = req.modeRequirement.options;
            this.publications = req.publicationRequirement.options;
          })
        );
  } else {
      this.data = this.proxy.getCampaignRequirements('')
      .pipe(
        tap(req => {
          this.form = new CampaignForm(req);
          this.modes = req.modeRequirement.options;
          this.publications = req.publicationRequirement.options;
        })
      );
    }
  }

  hasUnsavedChanges(): boolean {
    return true;
  }

  compareIntVerbose = (a?: { value: number } | null, b?: { value: number } | null) => 
    a?.value === b?.value;

  submit() {
    if (this.form) {
      const request = this.form?.toRequest;
      let delegate$: Observable<string>;

      const request$ = this.routeContext.data['isEditMode'] === true
        ? delegate$ = this.proxy.editCampaign(this.params.campaignId()!, request)
        : delegate$ = this.proxy.createCampaign(request)

      request$.subscribe({
        next: (x) => {
          this.snackbar.notify("Campaign saved successfully");
          this.router.navigate(['../'], { relativeTo: this.route });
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
