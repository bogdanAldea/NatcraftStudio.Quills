import { Component, inject } from '@angular/core';
import { ICampaignProxy } from '../../../core/proxies/campaign-proxy/campaign-proxy.abstract';
import { CAMPAIGN_PROXY } from '../../../core/proxies/campaign-proxy/campaign-proxy.token';
import { ResourceCard, ResourceCardViewModel, SnackbarService } from '@nat/ui';
import { ActivatedRoute, Router } from '@angular/router';
import { BehaviorSubject, catchError, distinctUntilChanged, map, Observable, of, OperatorFunction, switchMap } from 'rxjs';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { CampaignResponse, PagedCampaignResponse } from '../../../apis/game/campaigns';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { USER_FACADE } from '../../../core/auth/facades/user.facade.token';
import { ACCOUNT_PROXY } from '../../../core/proxies/account-proxy/account-proxy.token';
import { AccountResponse } from '../../../apis/system/accounts';

@Component({
  selector: 'nat-campaign-browser',
  imports: [
    CommonModule,

    // UI Custom Components
    ResourceCard,

    // MUI Component
    MatButtonModule,
    MatIconModule,
    MatPaginatorModule
  ],
  templateUrl: './campaign-browser.html',
  styleUrl: './campaign-browser.scss',
})
export class CampaignBrowser {
  private readonly campaignProxy = inject<ICampaignProxy>(CAMPAIGN_PROXY);
  private readonly accountProxy = inject(ACCOUNT_PROXY);
  private readonly snackbar = inject(SnackbarService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 3
  });

  pageSize = 3;
  resultsCount = 0;
  campaigns: Observable<ReadonlyArray<ResourceCardViewModel>> | undefined;

  ngOnInit() {
    this.campaigns = this._onPagedChanged$().pipe(
      this._getCampaigns(),
      this._mapToResourceModel(),
      this._handleError()
    )
  }

  changePage(event: PageEvent):void {
    this.pageChange.next(event);
  }

  goToCreate(): void {
    this.router.navigate(['new'], { relativeTo: this.route })
  }

  private _onPagedChanged$(): Observable<PageEvent> {
    return this.pageChange.pipe(
      distinctUntilChanged((current, next) => 
        current.pageIndex === next.pageIndex && 
        current.pageSize === next.pageSize)
    )
  }

  private _getCampaigns() {
    return switchMap(({ pageIndex, pageSize }: { pageIndex: number; pageSize: number }) =>
      this.campaignProxy.getCampaigns(pageSize, pageIndex + 1).pipe(
        switchMap((paged: PagedCampaignResponse) => {
          const userIdentityIds = paged.results.flatMap(campaign => campaign.members.map(member => member.userIdentityId));
          return this.accountProxy.getAccountsByIdentityIds(userIdentityIds).pipe(
            map(accounts => ({paged, accounts}))
          )
        })
      )
    );
  }

  private _mapToResourceModel(): OperatorFunction<{ paged: PagedCampaignResponse; accounts: ReadonlyArray<AccountResponse> },ReadonlyArray<ResourceCardViewModel>> {

    return map(({paged, accounts}) => {
      this.pageSize = paged.pageSize;
      this.resultsCount = paged.totalResultCount;

      const accountsByIdentityId = new Map(accounts.map(account => [account.userIdentityId, account]));
      return this._toResourceModel(paged.results, accountsByIdentityId);
    })
  }

  private _handleError(): OperatorFunction<ReadonlyArray<ResourceCardViewModel>, ReadonlyArray<ResourceCardViewModel>> {
    return catchError(() => {
      this.snackbar.notify("Something went wrong.");
      return of([] as ReadonlyArray<ResourceCardViewModel>);
    });
  }

  private _toResourceModel(campaigns: ReadonlyArray<CampaignResponse>, accounts: Map<string, AccountResponse>): ReadonlyArray<ResourceCardViewModel> {
    return campaigns.map(campaign => {
      const acts = campaign.members.map(x => accounts.get(x.userIdentityId));

      return {
        id: campaign.id,
        name: campaign.title,
        synopsis: campaign.synopsis,
        activity: campaign.activity.name,
        mode: campaign.mode.name[0],
        tags: campaign.tags,
        picture: campaign.pictureUrl,
        players: acts.map(a => a!.initials),
        route: campaign.id
      }
    })
  }
}