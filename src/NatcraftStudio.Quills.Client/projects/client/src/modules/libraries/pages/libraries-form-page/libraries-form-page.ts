import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { DropdownHelper, DropdownItem, FormFieldTemplate, WidgetServiceBus } from '@nat/ui';
import { LibraryProxy } from '../../proxies/library.proxy';
import { RouteContext, RouteDataStore, RouteParamStore, RoutingContextService } from '@nat/utils';
import { ActivatedRoute } from '@angular/router';
import { combineLatest, distinctUntilChanged, filter, map, MonoTypeOperatorFunction, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { LibraryRequirementsResponse } from '../../../../apis/catalog/library';
import { LibraryForm } from '../../forms/library.form';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';
import { MemberResponse } from '../../../../apis/game/campaigns';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { AccountApiClient, AccountResponse } from '../../../../apis/system/accounts';

export interface LibraryFormPageViewModel {
  form: LibraryForm;
  requirements: Readonly<LibraryRequirementsResponse>;
  members: ReadonlyArray<MemberAccount>;
}

export interface MemberAccount {
  member: Readonly<MemberResponse>;
  account: Readonly<AccountResponse>;
}

@Component({
  selector: 'nat-libraries-form-page',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    //------------------------
    FormFieldTemplate,
    //------------------------
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatCheckboxModule
  ],
  templateUrl: './libraries-form-page.html',
  styleUrl: './libraries-form-page.scss',
})
export class LibrariesFormPage {
  readonly libraryProxy = inject(LibraryProxy);
  readonly campaignProxy = inject(CampaignProxy);
  readonly accountProxy = inject(AccountApiClient);
  readonly dropdownWidgerBus = inject(WidgetServiceBus);
  readonly params = inject(RouteParamStore);
  readonly dataStore = inject(RouteDataStore);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService)
  readonly dropdownHelper = DropdownHelper;

  routeContext!: RouteContext;

  viewModel$: Observable<LibraryFormPageViewModel> | undefined;

  ngOnInit() {
    const params = this.routing.collectParams();
    this.routeContext = this.routing.getRouteContext(params, this.route);
    const isEditMode = this.routeContext.data['isEditMode'];

    this.viewModel$ = this._selectedCampaignId$().pipe(
      switchMap((campaignId) => {

        const requirements$ = this._getRequirementsForMode(isEditMode);
        const members$ = this._getCampaignMembers(campaignId);

        return combineLatest([requirements$, members$]).pipe(
          map(([requirements, members]): LibraryFormPageViewModel => ({
            form: new LibraryForm(requirements),
            requirements: requirements,
            members: members
          }))
        )
      })
    )
  }

  private _getRequirementsForMode(isEditMode: boolean) {
    return isEditMode
      ? this._selectedLibraryId$().pipe(this._getLibraryRequirements$())
      : this.libraryProxy.getLibraryRequirements('');
  }

  private _getCampaignMembers(campaignId: string) {
    return this.campaignProxy.getCampaignMembers(campaignId).pipe(
      switchMap(members => {
        const identityIds = members.map(member => member.userIdentityId);
        const accounts$ = this.accountProxy.getAccountsByIdentityIdsEndpoint(identityIds);

        return accounts$.pipe(
          map(accounts => {
            const accountByIdentityId = new Map(accounts.map(account => [account.userIdentityId, account]));

            return members.map(member => {
              const account = accountByIdentityId.get(member.userIdentityId)!
              
              const result: MemberAccount = {
                member: member,
                account: account
              }

              return result;
            })
          })
        )
      }
    ))
  }

  private _selectedLibraryId$(): Observable<string> {
    return this.dropdownWidgerBus
      .selected$(WidgetServiceBus.LIBRARY_SELECTOR_CHANNEL)
      .pipe(
        filter((item): item is DropdownItem => !!item && !!item.id),
        map(item => item.id),
        distinctUntilChanged()
      );
  }

  private _selectedCampaignId$(): Observable<string> {
    return this.dropdownWidgerBus
      .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        filter((item): item is DropdownItem => !!item && !!item.id),
        map(item => item.id),
        distinctUntilChanged()
      );
  }

  private _getLibraryRequirements$(): OperatorFunction<string, LibraryRequirementsResponse> {
    return switchMap((libraryId: string) => this.libraryProxy.getLibraryRequirements(libraryId))
  }

  submit(form: LibraryForm) {
    console.log('form data', form.value)
  }
}
