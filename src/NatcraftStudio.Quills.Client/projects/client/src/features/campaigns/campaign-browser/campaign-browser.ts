import { Component, inject } from '@angular/core';
import { ICampaignProxy } from '../../../core/proxies/campaign-proxy/campaign-proxy.abstract';
import { CAMPAIGN_PROXY } from '../../../core/proxies/campaign-proxy/campaign-proxy.token';
import { CampaignCardViewModel, CardActivityTemplate, CardNameTemplate, CardSynopsisTemplate, ResourceCard, ResourceCardViewModel, SnackbarService, CardTagsTemplate, CardPlayersTemplate } from '@nat/ui';
import { ActivatedRoute, Router } from '@angular/router';
import { BehaviorSubject, catchError, distinctUntilChanged, map, Observable, of, OperatorFunction, switchMap } from 'rxjs';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { CampaignResponse, PagedCampaignResponse } from '../../../apis/game/campaigns';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { ACCOUNT_PROXY } from '../../../core/proxies/account-proxy/account-proxy.token';
import { AccountResponse } from '../../../apis/system/accounts';
import { ResourceCardKind } from '../../../../../ui-lib/src/lib/components/cards/resource-card/resource-card.enums';
import { CardKindTemplateDirective } from '../../../../../ui-lib/src/lib/components/cards/resource-card/resource-card.directive';

@Component({
  selector: 'nat-campaign-browser',
  imports: [
    CommonModule,
    // UI Custom Components
    ResourceCard,
    CardKindTemplateDirective,
    CardNameTemplate,
    CardActivityTemplate,
    CardSynopsisTemplate,
    CardTagsTemplate,
    CardPlayersTemplate,
    
    // MUI Component
    MatButtonModule,
    MatIconModule,
    MatPaginatorModule,
    CardTagsTemplate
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
  public readonly kind = ResourceCardKind.Campaign;

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 3
  });

  pageSize = 3;
  resultsCount = 0;
  campaigns: Observable<ReadonlyArray<CampaignCardViewModel>> | undefined;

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

  private _mapToResourceModel(): OperatorFunction<{ paged: PagedCampaignResponse; accounts: ReadonlyArray<AccountResponse> },ReadonlyArray<CampaignCardViewModel>> {

    return map(({paged, accounts}) => {
      this.pageSize = paged.pageSize;
      this.resultsCount = paged.totalResultCount;

      const accountsByIdentityId = new Map(accounts.map(account => [account.userIdentityId, account]));
      return this._toResourceModel(paged.results, accountsByIdentityId);
    })
  }

  private _handleError(): OperatorFunction<ReadonlyArray<CampaignCardViewModel>, ReadonlyArray<CampaignCardViewModel>> {
    return catchError(() => {
      this.snackbar.notify("Something went wrong.");
      return of([] as ReadonlyArray<CampaignCardViewModel>);
    });
  }

  private _toResourceModel(campaigns: ReadonlyArray<CampaignResponse>, accounts: Map<string, AccountResponse>): ReadonlyArray<CampaignCardViewModel> {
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
        route: campaign.id,
        kind: ResourceCardKind.Campaign
      }
    })
  }
}