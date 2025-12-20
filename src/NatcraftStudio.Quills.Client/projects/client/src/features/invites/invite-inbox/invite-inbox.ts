import { Component, inject } from '@angular/core';
import { INVITE_PROXY } from '../../../core/proxies/invite-proxy/invite-proxy.token';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { BehaviorSubject, distinctUntilChanged, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { PagedReceivedInviteResponse } from '../../../apis/game/campaigns';
import { InvalidateStrategy } from '../../../core/proxies/invite-proxy/invite-proxy.abstract';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatTableModule } from '@angular/material/table';

@Component({
  selector: 'nat-invite-inbox',
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginatorModule,
    MatChipsModule,
    MatButtonModule
  ],
  templateUrl: './invite-inbox.html',
  styleUrl: './invite-inbox.scss',
})
export class InviteInbox {
  private readonly invitesProxy = inject(INVITE_PROXY);

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 10
  });

  pageSize = 10;
  resultsCount = 0;

  invites$: Observable<PagedReceivedInviteResponse> | undefined;

  columns: string[] = ['position', 'campaignTitle', 'campaignRole', 'sentBy', 'status', 'action'];

  ngOnInit(): void {
    this.invites$ = this._pageChanged$()
      .pipe(
        this._getReceivedInvites())
      .pipe(
        tap(result => this.pageSize = result.pageSize),
        tap(result => this.resultsCount = result.totalResultCount)
      )
  }

  changeInviteStatus(status: number, inviteId: string, campaignId: string): void {
    let action$: Observable<string>;
    const acceptCase = 0;
    const declineCase = 1;

    switch (status) {
      case acceptCase:
        action$ = this.invitesProxy.acceptInvite(campaignId, inviteId);
        break;
      case declineCase:
        action$ = this.invitesProxy.declineInvite(campaignId, inviteId);
        break;
      default:
        throw new Error('Error: Status for invite is not valid.')
    }

    action$.subscribe(() => this.invitesProxy.invalidate(InvalidateStrategy.All));
  }

  changePage(event: PageEvent) {
    this.pageChange.next(event);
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

  private _getReceivedInvites(): OperatorFunction<PageEvent, PagedReceivedInviteResponse> {
    return switchMap((paged: PageEvent) => this.invitesProxy.getReceivedInvites(paged.pageSize, paged.pageIndex + 1));
  }

  private _pageChanged$(): Observable<PageEvent> {
    return this.pageChange
      .pipe(distinctUntilChanged((current, next) =>
        current.pageIndex === next.pageIndex && current.pageSize === next.pageSize))
  }
}
