import { Component, inject, OnInit } from '@angular/core';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { BehaviorSubject, combineLatest, distinctUntilChanged, filter, map, merge, Observable, OperatorFunction, shareReplay, startWith, Subject, switchMap, take, tap } from 'rxjs';
import { PagedSentInviteResponse } from '../../../../apis/game/campaigns';
import { DropdownItem, WidgetServiceBus } from '@nat/ui';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButton } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { InvitesProxy } from '../../proxies/invites.proxy';

@Component({
  selector: 'nat-invites-sent-page',
  imports: [
    CommonModule,
    MatButton,
    MatTableModule,
    MatPaginatorModule,
    MatChipsModule,
  ],
  templateUrl: './invites-sent-page.html',
  styleUrl: './invites-sent-page.scss',
})
export class InvitesSentPage implements OnInit {
  private readonly proxy = inject(InvitesProxy);
  private readonly dropdownWidgerBus = inject(WidgetServiceBus)

  columns: string[] = ['position', 'emailAddress', 'campaignRole', 'status', 'action'];

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 10
  });

  pageSize = 10;
  resultsCount = 0;
  invites: Observable<PagedSentInviteResponse> | undefined;

  ngOnInit(): void {
    this.invites = combineLatest([this._selectedCampaignId$(), this._pageChanged$()])
      .pipe(
        this._getSendInvites())
      .pipe(
        tap(result => this.pageSize = result.pageSize),
        tap(result => this.resultsCount = result.totalResultCount)
      )
  }

  private _getSendInvites(): OperatorFunction<[string, PageEvent], PagedSentInviteResponse> {
    return switchMap(([id, paged]) => this.proxy.getSentInvites(id, paged.pageSize, paged.pageIndex + 1));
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

  private _pageChanged$(): Observable<PageEvent> {
    return this.pageChange
      .pipe(distinctUntilChanged((current, next) =>
        current.pageIndex === next.pageIndex && current.pageSize === next.pageSize))
  }

  changePage(event: PageEvent) {
    this.pageChange.next(event);
  }

  changeInviteStatus(status: number, inviteId: string, campaignId: string): void {
    let action$: Observable<string>;

    switch (status) {
      case 0:
        action$ = this.proxy.resendInvite(campaignId, inviteId)
        break;
      case 3:
        action$ = this.proxy.retractInvite(campaignId, inviteId)
        break
      default:
        throw new Error('Error: Status for invite is not valid.')
    }

    action$.subscribe(() => this.proxy.invalidate());
  }

  getCampaignRoleChipClass(role: number): string {
    return role === 0 ? 'game-master-chip' : 'player-chip';
  }

  getInviteStatusChipClass(status: number): string {
    switch (status) {
      case 0:
        return 'pending-status-chip';
      case 1:
        return 'accepted-status-chip';
      case 2:
        return 'declined-status-chip';
      case 3:
        return 'retracted-status-chip';
      default:
        throw new Error('Error: Status for invite is not valid.')
    }
  }

}
