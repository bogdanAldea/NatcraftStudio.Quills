import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { EmailValidator, FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Router, ActivatedRoute } from '@angular/router';
import { DropdownItem, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { RoutingContextService, RouteParamStore, RouteDataStore, RouteContext } from '@nat/utils';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';
import { InviteForm } from '../../forms/invite.forms';
import { IntVerbose, InviteRequirementResponse } from '../../../../apis/game/campaigns';
import { distinctUntilChanged, filter, map, Observable, switchMap, tap } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { InvitesProxy } from '../../proxies/invites.proxy';

@Component({
  selector: 'nat-invites-form-page',
  imports: [
    CommonModule,
    MatFormFieldModule, 
    MatInputModule, 
    MatIconModule, 
    MatSelectModule, 
    MatCheckboxModule, 
    ReactiveFormsModule,
    MatButtonModule,
    MatDividerModule
  ],
  providers: [
    SnackbarService
  ],
  templateUrl: './invites-form-page.html',
  styleUrl: './invites-form-page.scss',
})
export class InvitesFormPage implements OnInit {
  readonly proxy = inject(InvitesProxy);
  readonly snackbar = inject(SnackbarService);
  readonly router = inject(Router);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService)
  readonly dropdownWidgerBus = inject(WidgetServiceBus)
  readonly params = inject(RouteParamStore);
  readonly dataStore = inject(RouteDataStore);

  routeContext!: RouteContext;
  form: InviteForm | undefined;
  data: Observable<InviteRequirementResponse> | undefined;
  roles: IntVerbose[] = []

  ngOnInit() {
    const selectedCampaignId$ = this.dropdownWidgerBus
      .selected$('campaignSelectorChannel')
      .pipe(
        filter((item): item is DropdownItem => !!item && !!item.id),
        map(item => item.id),
        distinctUntilChanged()
      );

    this.data = selectedCampaignId$.pipe(
      switchMap(campaignId => this.proxy.getInviteRequirements(campaignId)),
      tap(requirements => {
        this.form = new InviteForm(requirements);
        this.roles = requirements.campaignRoleRequirement.options
      })
    );
  }

  compareIntVerbose = (a?: { value: number } | null, b?: { value: number } | null) =>
    a?.value === b?.value;

  submit() {
    if (this.form) {
      const request = this.form?.toRequest;

      this.proxy.sendInvite(this.params.campaignId()!, request).subscribe({
        next: (x) => {
          console.log('save success', x)
          this.snackbar.notify("Invite sent successfully");
          this.router.navigate(['../'], { relativeTo: this.route });
        },
        error: (response: HttpErrorResponse) => {
          this.snackbar.notify(`Error: ${response.error.detail}`)
        }
      })
    }
    else
      throw new Error("Error: Campaign form does not exist.")
  }
}
