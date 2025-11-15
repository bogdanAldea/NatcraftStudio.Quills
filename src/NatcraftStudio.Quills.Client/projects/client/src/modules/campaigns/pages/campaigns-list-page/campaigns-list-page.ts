import { Component, inject, model } from '@angular/core';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { BehaviorSubject, catchError, combineLatest, distinctUntilChanged, map, Observable, of, OperatorFunction, switchMap } from 'rxjs';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { ResourceCard, ResourceCardViewModel, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { CommonModule } from '@angular/common';
import { routes } from '../../../../app/app.routes';
import { MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { ActivatedRoute, Router } from '@angular/router';
import { CampaignResponse, PagedCampaignResponse } from '../../../../apis/game/campaigns';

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
  private readonly snackbar = inject(SnackbarService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly dropdownWidgerBus = inject(WidgetServiceBus)

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 3
  });

  pageSize = 3;
  resultsCount = 0;
  campaigns: Observable<ReadonlyArray<ResourceCardViewModel>> | undefined;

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

  private _mapPagedResults(): OperatorFunction<PagedCampaignResponse, ReadonlyArray<ResourceCardViewModel>> {
    return map((paged: PagedCampaignResponse) => {
      this.pageSize = paged.pageSize;
      this.resultsCount = paged.totalResultCount;
      return this._toResourceModel(paged.results);
    });
  }

  private _handlePagedError(): OperatorFunction<ReadonlyArray<ResourceCardViewModel>, ReadonlyArray<ResourceCardViewModel>> {
    return catchError(() => {
      this.snackbar.notify("Something went wrong.");
      return of([] as ReadonlyArray<ResourceCardViewModel>);
    });
  }

  private _pagedChanged(): Observable<PageEvent> {
    return  this.pageChange.pipe(
      distinctUntilChanged((a, b) => a.pageIndex === b.pageIndex && a.pageSize === b.pageSize))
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

  changePage(event: PageEvent):void {
    this.pageChange.next(event);
  }

  goToCreate(): void {
    this.router.navigate(['new'], { relativeTo: this.route })
  }
}
