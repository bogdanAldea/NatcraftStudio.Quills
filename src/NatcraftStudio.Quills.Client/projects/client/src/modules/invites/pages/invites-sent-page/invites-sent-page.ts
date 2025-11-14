import { Component, inject, OnInit } from '@angular/core';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { BehaviorSubject, combineLatest, distinctUntilChanged, filter, map, merge, Observable, shareReplay, startWith, Subject, switchMap, take, tap } from 'rxjs';
import { PagedSentInviteResponse } from '../../../../apis/game/campaigns';
import { DropdownItem, WidgetServiceBus } from '@nat/ui';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButton } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';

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
  private readonly proxy = inject(CampaignProxy);
  private readonly dropdownWidgerBus = inject(WidgetServiceBus)
  private readonly refresh$ = new Subject<void>();

  columns: string[] = ['position', 'emailAddress', 'campaignRole', 'status', 'action'];

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 4
  });

  pageSize = 4;
  resultsCount = 0;

  invites: Observable<PagedSentInviteResponse> | undefined;
  
  ngOnInit(): void {
    const selectedCampaignId$ = this.dropdownWidgerBus
      .selected$('campaignSelectorChannel')
      .pipe(
        filter((item): item is DropdownItem => !!item && !!item.id),
        map(item => item.id),
        distinctUntilChanged()
      );

    const pageChange$ = this.pageChange
      .pipe(
        distinctUntilChanged((a, b) => a.pageIndex === b.pageIndex && a.pageSize === b.pageSize)
      )

    const x = combineLatest([selectedCampaignId$, pageChange$])
      .pipe(
        switchMap(([id, paged]) => this.proxy.getSentInvites(id, paged.pageSize, paged.pageIndex)
          .pipe(
            tap(result => this.pageSize = result.pageSize),
            tap(result => this.resultsCount = result.totalResultCount)
          )
      ))
    
    this.invites = this.refresh$.pipe(
      startWith(void 0),
      switchMap(() => x),
      shareReplay({ bufferSize: 1, refCount: true })
    )
  }

  changePage(event: PageEvent) {
    this.pageChange.next(event);
  }

  changeInviteStatus(status: number, inviteId: string, campaignId: string): void {
    let action$: Observable<string>;

    switch(status) {
      case 0:
        action$ = this.proxy.resendInvite(campaignId, inviteId)
        break;
      case 3:
        action$ = this.proxy.retractInvite(campaignId, inviteId)
        break
      default:
        throw new Error('Error: Status for invite is not valid.')
    }

    action$.subscribe(() => this.refresh$.next());
  }

  getCampaignRoleChipClass(role: number): string {
    return role === 0 ? 'game-master-chip' : 'player-chip';
  }

  getInviteStatusChipClass(status: number): string {
    switch(status) {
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
