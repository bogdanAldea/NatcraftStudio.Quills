import { Component, inject } from '@angular/core';
import { CAMPAIGN_PROXY } from '../../../core/proxies/campaign-proxy/campaign-proxy.token';
import { DropdownItem, FormFieldTemplate, PictureField, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { ActivatedRoute, Router } from '@angular/router';
import { CampaignForm } from './campaign-editor.form';
import { distinctUntilChanged, filter, map, MonoTypeOperatorFunction, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { CampaignRequirementResponse } from '../../../apis/game/campaigns';
import { ChipHelper } from '../../../core/helpers/chip.helper';
import { DropdownHelper } from '../../../core/helpers/dropdown.helper';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { MatCheckbox, MatCheckboxModule } from '@angular/material/checkbox';
import { MatChipsModule } from '@angular/material/chips';
import { MatButton, MatButtonModule } from '@angular/material/button';
import { MatIcon, MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { HttpErrorResponse } from '@angular/common/http';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'nat-campaign-editor',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    // Custom UI Components
    FormFieldTemplate,
    PictureField,

    // MUI Components
    MatButtonModule,
    MatCheckboxModule,
    MatChipsModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule
  ],
  templateUrl: './campaign-editor.html',
  styleUrl: './campaign-editor.scss',
})
export class CampaignEditor {
  private readonly campaignProxy = inject(CAMPAIGN_PROXY);
  private readonly snackbarService = inject(SnackbarService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly widgetServiceBus = inject(WidgetServiceBus);
  public readonly dropdownHelper = DropdownHelper;

  public selectedCampaignId: string | undefined;
  public form: CampaignForm | undefined;
  public chipHelper: ChipHelper | undefined;
  public picturePreviewUrl: string | null | undefined;
  public data$: Observable<CampaignRequirementResponse> | undefined;

  ngOnInit() {
    const isEditMode = this.route.snapshot.data["isEditMode"];

    this.data$ = this._getRequirementsForMode(isEditMode).pipe(
      this._setProperties()
    )
  }

  submit() {
    if (this.form) {
      const request = this.form.toRequest();
      let delegate$: Observable<string>;
      const isEditMode = this.route.snapshot.data["isEditMode"];

      isEditMode
        ? delegate$ = this.campaignProxy.editCampaign(this.selectedCampaignId!, request)
        : delegate$ = this.campaignProxy.createCampaign(request);

      delegate$.subscribe({
        next: () => this._onSuccessSubmit(),
        error: (response: HttpErrorResponse) => this._onFailureSubmit(response)
      })
    }
  }

  private _getRequirementsForMode(isEditMode: boolean): Observable<CampaignRequirementResponse> {
    return isEditMode
      ? this._selectedCampaignId$().pipe(
          this._getCampaignRequirementsForUpdate$())
      : this.campaignProxy.getCampaignRequirements('')
  }

  private _selectedCampaignId$(): Observable<string> {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        tap(a => this.selectedCampaignId = a.id),
        map(item => item.id),
        distinctUntilChanged()
      );
  }

  private _getCampaignRequirementsForUpdate$(): OperatorFunction<string, CampaignRequirementResponse> {
    return switchMap((campaignId: string) => this.campaignProxy.getCampaignRequirements(campaignId))
  }

  private _setProperties(): MonoTypeOperatorFunction<CampaignRequirementResponse> {
    return tap(requirements => {
      this.form = new CampaignForm(requirements);
      this.chipHelper = new ChipHelper(this.form.tags, requirements.tagsRequirement.value ?? []);
      this.picturePreviewUrl = requirements.pictureRequirement.url;
    })
  }

  private _onSuccessSubmit() {
    this.snackbarService.notify("Campaign saved successfully");
    this.router.navigate(['../'], { relativeTo: this.route });
  }

  private _onFailureSubmit(response: HttpErrorResponse) {
    this.snackbarService.notify(`Error: ${response.error.detail}`)
  }
}