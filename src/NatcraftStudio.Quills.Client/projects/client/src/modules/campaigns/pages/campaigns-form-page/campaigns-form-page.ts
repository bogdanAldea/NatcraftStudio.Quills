import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { PictureField, CommaSeparatedInputDirective, SnackbarService, WidgetServiceBus, DropdownItem } from '@nat/ui';
import { CampaignRequirementResponse } from '../../../../apis/game/campaigns';
import { CampaignForm } from '../../forms/campaigns.forms';
import { distinctUntilChanged, filter, map, Observable, switchMap, tap } from 'rxjs';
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
  previewUrl: string | null | undefined;

  ngOnInit() {
  const params = this.routing.collectParams();
  this.routeContext = this.routing.getRouteContext(this.route);

  if (this.routeContext.data['isEditMode']) {
    // Stream of valid, distinct campaign ids from the widget
    const selectedCampaignId$ = this.dropdownWidgerBus
      .selected$('campaignSelectorChannel')
      .pipe(
        filter((item): item is DropdownItem => !!item && !!item.id),
        map(item => item.id),
        distinctUntilChanged()
      );

    this.data = selectedCampaignId$.pipe(
      switchMap(campaignId => this.proxy.getCampaignRequirements(campaignId)),
      tap(requirements => {
        this.form = new CampaignForm(requirements);
        this.modes = requirements.modeRequirement.options;
        this.publications = requirements.publicationRequirement.options;
        this.previewUrl = requirements.pictureRequirement.url
        console.log('tap image', requirements.pictureRequirement.value)
      })
    );
  } else {
    this.data = this.proxy.getCampaignRequirements('')
      .pipe(
        tap(requirements => {
          this.form = new CampaignForm(requirements);
          this.modes = requirements.modeRequirement.options;
          this.publications = requirements.publicationRequirement.options;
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
      console.log('submitted form')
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
