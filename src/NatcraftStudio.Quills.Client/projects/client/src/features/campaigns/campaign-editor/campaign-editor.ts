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
import { EditorPage } from '../../../shared/pages/editor.page';
import { CampaignRequestModel } from '../__shared/models/campaign.model';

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
export class CampaignEditor extends EditorPage<CampaignForm, CampaignRequestModel, CampaignRequirementResponse> {
  private readonly campaignProxy = inject(CAMPAIGN_PROXY);
  private readonly widgetServiceBus = inject(WidgetServiceBus);

  public chipHelper: ChipHelper | undefined;
  public picturePreviewUrl: string | null | undefined;


  ngOnInit(): void {
    this.initializePage()
  }

  protected override create(request: CampaignRequestModel): Observable<string> {
    return this.campaignProxy.createCampaign(request)
  }

  protected override update(id: string, request: CampaignRequestModel): Observable<string> {
    return this.campaignProxy.editCampaign(id, request)
  }

  protected override getCreateRequirements(): Observable<CampaignRequirementResponse> {
    return this.campaignProxy.getCampaignRequirements('')
  }

  protected override getUpdateRequirements(): OperatorFunction<string, CampaignRequirementResponse> {
    return switchMap((campaignId: string) => this.campaignProxy.getCampaignRequirements(campaignId))
  }

  protected override selectedResourceId$(): Observable<string> {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        tap(a => this.selectedResourceId = a.id),
        map(item => item.id),
        distinctUntilChanged()
      );
  }

  protected override setProperties(): MonoTypeOperatorFunction<CampaignRequirementResponse> {
    return tap(requirements => {
      this.form = new CampaignForm(requirements);
      this.chipHelper = new ChipHelper(this.form.tags, requirements.tagsRequirement.value ?? []);
      this.picturePreviewUrl = requirements.pictureRequirement.url;
    })
  }
}