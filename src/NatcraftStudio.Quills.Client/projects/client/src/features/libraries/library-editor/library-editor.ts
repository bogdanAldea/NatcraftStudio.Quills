import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { DropdownItem, FormFieldTemplate, WidgetServiceBus } from '@nat/ui';
import { ILibraryProxy } from '../../../core/proxies/library-proxy/library-proxy.abstract';
import { LIBRARY_PROXY } from '../../../core/proxies/library-proxy/library-proxy.token';
import { IMemberProxy } from '../../../core/proxies/member-proxy/member-proxy.abstract';
import { MEMBER_PROXY } from '../../../core/proxies/member-proxy/member-proxy.token';
import { IAccountProxy } from '../../../core/proxies/account-proxy/account-proxy.abstract';
import { ACCOUNT_PROXY } from '../../../core/proxies/account-proxy/account-proxy.token';
import { DropdownHelper } from '../../../core/helpers/dropdown.helper';
import { ActivatedRoute } from '@angular/router';
import { Observable, filter, map, distinctUntilChanged, OperatorFunction, switchMap, combineLatest } from 'rxjs';
import { LibraryFormPageViewModel, MemberAccount } from '../__shared/models/library-form.model';
import { LibraryRequirementsResponse } from '../../../apis/catalog/library';
import { MemberResponse } from '../../../apis/game/campaigns';
import { AccountResponse } from '../../../apis/system/accounts';
import { LibraryForm } from './library-editor.form';

@Component({
  selector: 'nat-library-editor',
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
  templateUrl: './library-editor.html',
  styleUrl: './library-editor.scss',
})
export class LibraryEditor {
  private readonly libraryProxy = inject<ILibraryProxy>(LIBRARY_PROXY);
  private readonly memberProxy = inject<IMemberProxy>(MEMBER_PROXY);
  private readonly accountProxy = inject<IAccountProxy>(ACCOUNT_PROXY);
  private readonly widgetServiceBus = inject(WidgetServiceBus);
  private readonly route = inject(ActivatedRoute);
  public readonly dropdownHelper = DropdownHelper;

  public viewModel$: Observable<LibraryFormPageViewModel> | undefined;

  ngOnInit() {
    const isEditMode = this.route.snapshot.data["isEditMode"];

    this.viewModel$ = this._selectedCampaignId$().pipe(
      switchMap((campaignId: string) => {
        const requirements$ = this._getRequirementsForMode(isEditMode);
        const members$ = this.getCampaignMembersWithAccounts(campaignId);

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

  private _selectedLibraryId$(): Observable<string> {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.LIBRARY_SELECTOR_CHANNEL)
  }

  private _selectedCampaignId$(): Observable<string> {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL);
  }

  private _getRequirementsForMode(isEditMode: boolean) {
    return isEditMode
      ? this._selectedLibraryId$().pipe(this._getLibraryRequirements$())
      : this.libraryProxy.getRequirements('');
  }

  private _getLibraryRequirements$(): OperatorFunction<string, LibraryRequirementsResponse> {
      return switchMap((libraryId: string) => this.libraryProxy.getRequirements(libraryId))
  }

  private getCampaignMembersWithAccounts(campaignId: string): Observable<ReadonlyArray<MemberAccount>> {
    return this.memberProxy.getCampaignMembers(campaignId).pipe(
      switchMap((members: ReadonlyArray<MemberResponse>) => {
        const identityIds = members.map(member => member.userIdentityId);
        const accounts$ = this.accountProxy.getAccountsByIdentityIds(identityIds);

        return accounts$.pipe(
          map((accounts: ReadonlyArray<AccountResponse>) => {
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
      })
    )
  }
}
