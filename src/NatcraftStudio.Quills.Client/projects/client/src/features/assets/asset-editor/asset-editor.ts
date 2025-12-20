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
import { ChipHelper, DropdownHelper, DropdownItem, FormFieldTemplate, PictureField, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { ASSET_PROXY } from '../../../core/proxies/asset-proxy/asset-proxy.token';
import { Router, ActivatedRoute } from '@angular/router';
import { AssetForm } from './asset-editor.form';
import { AssetDefinitionOption, AssetDefinitionRequirementOption, AssetRequirementResponse, AssetTemplateRequirementOption, LibraryRequirementOption } from '../../../apis/catalog/assets';
import { distinctUntilChanged, EMPTY, map, MonoTypeOperatorFunction, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { RouteParamStore } from '@nat/utils';
import { EditorPage } from '../../../shared/pages/editor.page';
import { AssetRequestModel } from '../__shared/models/asset.model';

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
export class AssetEditor extends EditorPage<AssetForm, AssetRequestModel, AssetRequirementResponse> {
  private readonly assetProxy = inject(ASSET_PROXY);
  private readonly widgetServiceBus = inject(WidgetServiceBus);
  private readonly params = inject(RouteParamStore);

  public chipHelper: ChipHelper | undefined;
  public picturePreviewUrl: string | null | undefined;

  public requirement: AssetRequirementResponse | undefined; 
  public definitions: AssetDefinitionRequirementOption[] = [];
  public tamplates: AssetTemplateRequirementOption[] = [];
  public libraries: LibraryRequirementOption[] = [];

  ngOnInit(): void {
    this.initializePage()
  }

  protected override create(request: AssetRequestModel): Observable<string> {
    return this.assetProxy.createAsset(request);
  }

  protected override update(id: string, request: AssetRequestModel): Observable<string> {
    return this.assetProxy.editAsset(id, request)
  }

  protected override getCreateRequirements(): Observable<AssetRequirementResponse> {
    if (this.params.campaignId() !== null)
      return this.assetProxy.getAssetRequirements('', this.params.campaignId()!)

    throw new Error(`Asset id does not exists. Id = ${this.selectedResourceId}`)
  }

  protected override getUpdateRequirements(): OperatorFunction<string, AssetRequirementResponse> {
    if (this.params.campaignId() !== null)
      return switchMap((assetId: string) => this.assetProxy.getAssetRequirements(assetId, this.params.campaignId()!))
    
    throw new Error(`Asset id does not exists. Id = ${this.selectedResourceId}`)
  }

  protected override selectedResourceId$(): Observable<string> {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.ASSET_SELECTOR_CHANNEL)
      .pipe(
        tap((item: DropdownItem) => this.selectedResourceId = item.id),
        map((item: DropdownItem) => item.id),
        distinctUntilChanged()
      );
  }

  protected override setProperties(): MonoTypeOperatorFunction<AssetRequirementResponse> {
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

  private _onDefinitionSelectionSetTemplates(requirements: AssetRequirementResponse) {
    this.form?.definition.valueChanges.subscribe(definition => {
      this.tamplates = requirements.assetTemplateRequirement.options
        .filter(template => template.data?.definitionId === definition.id)

      this.form?.template.reset()
    })
  }
}
