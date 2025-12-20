import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { DropdownHelper, DropdownItem, FormFieldTemplate, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { INVITE_PROXY } from '../../../core/proxies/invite-proxy/invite-proxy.token';
import { Router, ActivatedRoute } from '@angular/router';
import { RouteParamStore } from '@nat/utils';
import { filter, map, distinctUntilChanged, OperatorFunction, switchMap, Observable, MonoTypeOperatorFunction, tap } from 'rxjs';
import { InviteRequirementResponse } from '../../../apis/game/campaigns';
import { InviteForm } from './invite.-composer.form';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'nat-invite-composer',
  imports: [
    CommonModule,
    ReactiveFormsModule,

    FormFieldTemplate,

    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatSelectModule,
    MatCheckboxModule,
    MatButtonModule,
    MatDividerModule
  ],
  providers: [
    SnackbarService
  ],
  templateUrl: './invite-composer.html',
  styleUrl: './invite-composer.scss',
})
export class InviteComposer {
  readonly proxy = inject(INVITE_PROXY);
  readonly snackbarService = inject(SnackbarService);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);
  readonly widgetServiceBus = inject(WidgetServiceBus)
  readonly params = inject(RouteParamStore);
  readonly dropdownHelper = DropdownHelper;

  data: Observable<InviteRequirementResponse> | undefined;
  form: InviteForm | undefined;

  ngOnInit() {
    this.data = this._selectedCampaignId$().pipe(
      this._getInviteRequirements$(),
      this._setProperties$()
    )
  }

  submit() {
    if (this.form) {
      const request = this.form.toRequest;

      this.proxy.sendInvite(this.params.campaignId()!, request).subscribe({
        next: () => {
          this.snackbarService.notify("Invite sent successfully");
          this.router.navigate(['../'], { relativeTo: this.route });
        },
        error: (response: HttpErrorResponse) => {
          this.snackbarService.notify(`Error: ${response.error.detail}`)
        }
      })
    }
    
    else
      throw new Error("Error: Campaign form does not exist.")
  }

  private _selectedCampaignId$() {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        filter((campaign): campaign is DropdownItem => !!campaign && !!campaign.id),
        map(campaign => campaign.id),
        distinctUntilChanged()
      );
  }

  private _getInviteRequirements$(): OperatorFunction<string, InviteRequirementResponse> {
    return switchMap((campaignId: string) => this.proxy.getInviteRequirements(campaignId))
  }

  private _setProperties$(): MonoTypeOperatorFunction<InviteRequirementResponse> {
    return tap((requirements: InviteRequirementResponse) => {
        this.form = new InviteForm(requirements);
      })
  }
}
