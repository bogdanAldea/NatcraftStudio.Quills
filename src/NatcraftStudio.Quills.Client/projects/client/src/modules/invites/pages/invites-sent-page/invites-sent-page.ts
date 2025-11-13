import { Component, inject, OnInit } from '@angular/core';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { BehaviorSubject, combineLatest, distinctUntilChanged, filter, map, merge, Observable, switchMap, take, tap } from 'rxjs';
import { PagedSentInviteResponse } from '../../../../apis/game/campaigns';
import { DropdownItem, WidgetServiceBus } from '@nat/ui';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';

@Component({
  selector: 'nat-invites-sent-page',
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginatorModule
  ],
  templateUrl: './invites-sent-page.html',
  styleUrl: './invites-sent-page.scss',
})
export class InvitesSentPage implements OnInit {
  private readonly proxy = inject(CampaignProxy);
  readonly dropdownWidgerBus = inject(WidgetServiceBus)

  columns: string[] = ['position', 'emailAddress', 'campaignRole', 'status'];

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 10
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

    this.invites = combineLatest([selectedCampaignId$, pageChange$])
      .pipe(
        switchMap(([id, paged]) => this.proxy.getSentInvites(id, paged.pageSize, paged.pageIndex)
          .pipe(
            tap(result => this.pageSize = result.pageSize),
            tap(result => this.resultsCount = result.totalResultCount)
          )
      ))
  }

  changePage(event: PageEvent) {
    this.pageChange.next(event);
  }

}
