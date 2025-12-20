import { Component, inject } from '@angular/core';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { BehaviorSubject, catchError, distinctUntilChanged, map, Observable, of, OperatorFunction, switchMap } from 'rxjs';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { CampaignCardViewModel, ResourceCard, ResourceCardViewModel, SnackbarService } from '@nat/ui';
import { CommonModule } from '@angular/common';
import { MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { ActivatedRoute, Router } from '@angular/router';
import { CampaignResponse, PagedCampaignResponse } from '../../../../apis/game/campaigns';
import { UserProxy } from '../../../../authentication/user.proxy';
import { ResourceCardKind } from '../../../../../../ui-lib/src/lib/components/cards/resource-card/resource-card.enums';

@Component({
  selector: 'nat-campaigns-list-page',
  imports: [
    CommonModule,
    ResourceCard,

    MatButton,
    MatIcon,
    MatPaginatorModule
  ],
  providers: [
    SnackbarService,
  ],
  templateUrl: './campaigns-list-page.html',
  styleUrl: './campaigns-list-page.scss',
})
export class CampaignsListPage {
  private readonly proxy = inject(CampaignProxy);
  private readonly userProxy = inject(UserProxy);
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
  campaigns: Observable<ReadonlyArray<CampaignCardViewModel>> | undefined;

  ngOnInit() {
    this.campaigns = this._pagedChanged().pipe(
      this._getCampaignsForUser(),
      this._mapPagedResults(),
      this._handlePagedError()
    )
  }

  private _getCampaignsForUser(): OperatorFunction<{ pageIndex: number; pageSize: number }, PagedCampaignResponse> {
    return switchMap(({ pageIndex, pageSize }: { pageIndex: number; pageSize: number }) =>
      this.proxy.getCampaigns(pageSize, pageIndex + 1)
    );
  }

  private _mapPagedResults(): OperatorFunction<PagedCampaignResponse, ReadonlyArray<CampaignCardViewModel>> {
    return map((paged: PagedCampaignResponse) => {
      this.pageSize = paged.pageSize;
      this.resultsCount = paged.totalResultCount;
      return this._toResourceModel(paged.results);
    });
  }

  private _handlePagedError(): OperatorFunction<ReadonlyArray<CampaignCardViewModel>, ReadonlyArray<CampaignCardViewModel>> {
    return catchError(() => {
      this.snackbar.notify("Something went wrong.");
      return of([] as ReadonlyArray<CampaignCardViewModel>);
    });
  }

  private _pagedChanged(): Observable<PageEvent> {
    return  this.pageChange.pipe(
      distinctUntilChanged((a, b) => a.pageIndex === b.pageIndex && a.pageSize === b.pageSize))
  }

  private _toResourceModel(campaigns: ReadonlyArray<CampaignResponse>): ReadonlyArray<CampaignCardViewModel> {
    return campaigns.map(campaign => ({
      id: campaign.id,
      name: campaign.title,
      synopsis: campaign.synopsis,
      activity: campaign.activity.name,
      mode: campaign.mode.name[0],
      tags: campaign.tags,
      picture: campaign.pictureUrl,
      players: [],
      route: campaign.id,
      kind: ResourceCardKind.Campaign
    }));
  }

  changePage(event: PageEvent):void {
    this.pageChange.next(event);
  }

  goToCreate(): void {
    this.router.navigate(['new'], { relativeTo: this.route })
  }
}
