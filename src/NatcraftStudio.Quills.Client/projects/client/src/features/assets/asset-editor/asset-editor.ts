import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { ChipHelper, DropdownHelper, FormFieldTemplate, PictureField, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { ASSET_PROXY } from '../../../core/proxies/asset-proxy/asset-proxy.token';
import { Router, ActivatedRoute } from '@angular/router';
import { AssetForm } from './asset-editor.form';
import { AssetDefinitionOption, AssetDefinitionRequirementOption, AssetRequirementResponse, AssetTemplateRequirementOption, LibraryRequirementOption } from '../../../apis/catalog/assets';
import { distinctUntilChanged, EMPTY, map, MonoTypeOperatorFunction, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { RouteParamStore } from '@nat/utils';

@Component({
  selector: 'nat-asset-editor',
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
  templateUrl: './asset-editor.html',
  styleUrl: './asset-editor.scss',
})
export class AssetEditor {
  private readonly assetProxy = inject(ASSET_PROXY);
  private readonly snackbarService = inject(SnackbarService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly widgetServiceBus = inject(WidgetServiceBus);
  private readonly params = inject(RouteParamStore);
  public readonly dropdownHelper = DropdownHelper;

  public selectedAssetId: string | undefined;
  public form: AssetForm | undefined;
  public chipHelper: ChipHelper | undefined;
  public picturePreviewUrl: string | null | undefined;
  public data$: Observable<AssetRequirementResponse> = EMPTY;

  public requirement: AssetRequirementResponse | undefined; 
  public definitions: AssetDefinitionRequirementOption[] = [];
  public tamplates: AssetTemplateRequirementOption[] = [];
  public libraries: LibraryRequirementOption[] = [];

  ngOnInit() {
    const isEditMode = this.route.snapshot.data["isEditMode"];

    this.data$ = this._getRequirementsForMode(isEditMode).pipe(
      this._setProperties(),
    )
  }

  submit() {
    if (this.form) {
      const request = this.form.toRequest();
      let delegate$: Observable<string>;
      const isEditMode = this.route.snapshot.data["isEditMode"];

      isEditMode
        ? delegate$ = this.assetProxy.editAsset(this.selectedAssetId!, request)
        : delegate$ = this.assetProxy.createAsset(request);

      delegate$.subscribe({
        next: () => this._onSuccessSubmit(),
        error: (response: HttpErrorResponse) => this._onFailureSubmit(response)
      })
    }
  }

  private _getRequirementsForMode(isEditMode: boolean): Observable<AssetRequirementResponse> {
    return isEditMode
      ? this._selectedAssetId$().pipe(
          this._getCampaignRequirementsForUpdate$())
      : this.assetProxy.getAssetRequirements('', this.params.campaignId()!)
  }

  private _selectedAssetId$(): Observable<string> {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.ASSET_SELECTOR_CHANNEL)
      .pipe(
        tap(a => this.selectedAssetId = a.id),
        map(item => item.id),
        distinctUntilChanged()
      );
  }

  private _getCampaignRequirementsForUpdate$(): OperatorFunction<string, AssetRequirementResponse> {
    return switchMap((assetId: string) => this.assetProxy.getAssetRequirements(assetId, this.params.campaignId()!))
  }

  private _setProperties(): MonoTypeOperatorFunction<AssetRequirementResponse> {
    return tap(requirements => {
      this.definitions = requirements.assetDefinitionRequirement.options,
      this.tamplates = requirements.assetTemplateRequirement.options,
      this.libraries = requirements.libraryRequirement.options,
      this.form = new AssetForm(requirements);
      this.chipHelper = new ChipHelper(this.form.tags, requirements.tagsRequirement.value ?? []);
      this.picturePreviewUrl = requirements.pictureRequirement.url;
      
      this._onDefinitionSelectionSetTemplates(requirements)
    })
  }

  private _onSuccessSubmit() {
    this.snackbarService.notify("Asset saved successfully");
    this.router.navigate(['../'], { relativeTo: this.route });
  }

  private _onFailureSubmit(response: HttpErrorResponse) {
    this.snackbarService.notify(`Error: ${response.error.detail}`)
  }

  private _onDefinitionSelectionSetTemplates(requirements: AssetRequirementResponse) {
    this.form?.definition.valueChanges.subscribe(definition => {
      this.tamplates = requirements.assetTemplateRequirement.options
        .filter(template => template.data?.definitionId === definition.id)

      this.form?.template.reset()
    })
  }
}
