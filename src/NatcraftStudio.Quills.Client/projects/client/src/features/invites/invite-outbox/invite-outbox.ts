import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { MatButton } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTableModule } from '@angular/material/table';
import { INVITE_PROXY } from '../../../core/proxies/invite-proxy/invite-proxy.token';
import { DropdownItem, WidgetServiceBus } from '@nat/ui';
import { BehaviorSubject, combineLatest, distinctUntilChanged, filter, map, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { PagedSentInviteResponse } from '../../../apis/game/campaigns';
import { InvalidateStrategy } from '../../../core/proxies/invite-proxy/invite-proxy.abstract';

@Component({
  selector: 'nat-invite-outbox',
  imports: [
    CommonModule,
    MatButton,
    MatTableModule,
    MatPaginatorModule,
    MatChipsModule,
  ],
  templateUrl: './invite-outbox.html',
  styleUrl: './invite-outbox.scss',
})
export class InviteOutbox {
  private readonly inviteProxy = inject(INVITE_PROXY);
  private readonly widgetServiceBus = inject(WidgetServiceBus);

  columns: string[] = ['position', 'emailAddress', 'campaignRole', 'status', 'action'];

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 10
  });

  pageSize = 10;
  resultsCount = 0;
  invites: Observable<PagedSentInviteResponse> | undefined;

  get hasInvites(): boolean {
    return this.resultsCount > 0;
  }

  ngOnInit(): void {
    this.invites = combineLatest([this._selectedCampaignId$(), this._pageChanged$()])
      .pipe(
        this._getSendInvites())
      .pipe(
        tap(result => this.pageSize = result.pageSize),
        tap(result => this.resultsCount = result.totalResultCount)
      )
  }

  changePage(event: PageEvent) {
    this.pageChange.next(event);
  }

  changeInviteStatus(status: number, inviteId: string, campaignId: string): void {
    let action$: Observable<string>;

    switch (status) {
      case 0:
        action$ = this.inviteProxy.resendInvite(campaignId, inviteId)
        break;
      case 3:
        action$ = this.inviteProxy.retractInvite(campaignId, inviteId)
        break
      default:
        throw new Error('Error: Status for invite is not valid.')
    }

    action$.subscribe(() => this.inviteProxy.invalidate(InvalidateStrategy.All));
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

  private _getSendInvites(): OperatorFunction<[string, PageEvent], PagedSentInviteResponse> {
    return switchMap(([id, paged]) => this.inviteProxy.getSentInvites(id, paged.pageSize, paged.pageIndex + 1));
  }

  private _selectedCampaignId$(): Observable<string> {
    return this.widgetServiceBus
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
}
