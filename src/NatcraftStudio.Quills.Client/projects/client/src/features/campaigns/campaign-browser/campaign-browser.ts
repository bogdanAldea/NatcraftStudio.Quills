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
      this._mapCampaignsToResourceModel(),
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

  private _getCampaigns(): OperatorFunction<{ pageIndex: number; pageSize: number }, PagedCampaignResponse> {
    return switchMap(({ pageIndex, pageSize }: { pageIndex: number; pageSize: number }) =>
      this.campaignProxy.getCampaigns(pageSize, pageIndex + 1)
    );
  }

  private _mapCampaignsToResourceModel(): OperatorFunction<PagedCampaignResponse, ReadonlyArray<ResourceCardViewModel>> {
    return map((paged: PagedCampaignResponse) => {
      this.pageSize = paged.pageSize;
      this.resultsCount = paged.totalResultCount;
      return this._toResourceModel(paged.results);
    });
  }

  private _handleError(): OperatorFunction<ReadonlyArray<ResourceCardViewModel>, ReadonlyArray<ResourceCardViewModel>> {
    return catchError(() => {
      this.snackbar.notify("Something went wrong.");
      return of([] as ReadonlyArray<ResourceCardViewModel>);
    });
  }

  private _toResourceModel(campaigns: ReadonlyArray<CampaignResponse>): ReadonlyArray<ResourceCardViewModel> {
    return campaigns.map(campaign => ({
      id: campaign.id,
      name: campaign.title,
      synopsis: campaign.synopsis,
      activity: campaign.activity.name,
      mode: campaign.mode.name[0],
      tags: campaign.tags,
      picture: campaign.pictureUrl,
      players: campaign.players,
      route: campaign.id
    }));
  }
}