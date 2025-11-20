import { Component, inject } from '@angular/core';
import { InvitesProxy } from '../../proxies/invites.proxy';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { BehaviorSubject, distinctUntilChanged, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { PagedReceivedInviteResponse } from '../../../../apis/game/campaigns';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'nat-invites-received-page',
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginatorModule,
    MatChipsModule,
    MatButtonModule
  ],
  templateUrl: './invites-received-page.html',
  styleUrl: './invites-received-page.scss',
})
export class InvitesReceivedPage {
  private readonly proxy = inject(InvitesProxy);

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
        action$ = this.proxy.acceptInvite(campaignId, inviteId);
        break;
      case declineCase:
        action$ = this.proxy.declineInvite(campaignId, inviteId);
        break;
      default:
        throw new Error('Error: Status for invite is not valid.')
    }

    action$.subscribe(() => this.proxy.invalidate());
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
    return switchMap((paged: PageEvent) => this.proxy.getReceivedInvites(paged.pageSize, paged.pageIndex + 1));
  }

  private _pageChanged$(): Observable<PageEvent> {
    return this.pageChange
      .pipe(distinctUntilChanged((current, next) =>
        current.pageIndex === next.pageIndex && current.pageSize === next.pageSize))
  }
}
