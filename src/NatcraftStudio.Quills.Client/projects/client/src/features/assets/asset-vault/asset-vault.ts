import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { ResourceCard, SnackbarService, WidgetServiceBus } from '@nat/ui';
import { BehaviorSubject, catchError, combineLatest, distinctUntilChanged, EMPTY, map, Observable, of, OperatorFunction, switchMap, tap } from 'rxjs';
import { IAssetProxy } from '../../../core/proxies/asset-proxy/asset-proxy.abstract';
import { ASSET_PROXY } from '../../../core/proxies/asset-proxy/asset-proxy.token';
import { Router, ActivatedRoute } from '@angular/router';
import { AssetCode } from '../__shared/models/asset.enum';

@Component({
  selector: 'nat-asset-vault',
  imports: [
    CommonModule,

    // UI Custom Components
    ResourceCard,

    // MUI Component
    MatButtonModule,
    MatIconModule,
    MatPaginatorModule
  ],
  templateUrl: './asset-vault.html',
  styleUrl: './asset-vault.scss',
})
export class AssetVault {
  private readonly assetProxy = inject<IAssetProxy>(ASSET_PROXY);
  private readonly snackbar = inject(SnackbarService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly widgetServiceBus = inject(WidgetServiceBus);

  pageChange = new BehaviorSubject<PageEvent>({
    pageIndex: 0,
    length: 0,
    pageSize: 3
  });

  pageSize = 3;
  resultsCount = 0;

  assets: Observable<ReadonlyArray<any>> = EMPTY;
  selectedLibraryId: string | undefined;

  ngOnInit() {

    const assetCode = this.route.snapshot.data['assetCode']

    const x = combineLatest([this._onPagedChanged$(), this._onSelectedLibrary$()])
      .pipe(
        switchMap(([a, b]) => this.assetProxy.getAssets(b, assetCode, a.pageSize, a.pageIndex + 1))
      )
      .subscribe()
  }

  changePage(event: PageEvent):void {
    this.pageChange.next(event);
  }

  private _onPagedChanged$(): Observable<PageEvent> {
    return this.pageChange.pipe(
      distinctUntilChanged((current, next) => 
        current.pageIndex === next.pageIndex && 
        current.pageSize === next.pageSize)
    )
  }

  private _onSelectedLibrary$(): Observable<string> {
    return this.widgetServiceBus
      .selected$(WidgetServiceBus.LIBRARY_SELECTOR_CHANNEL)
      .pipe(
        tap(a => this.selectedLibraryId = a.id),
        map(item => item.id),
        distinctUntilChanged()
    );
  }

  private _handleError(): OperatorFunction<ReadonlyArray<any>, ReadonlyArray<any>> {
    return catchError(() => {
      this.snackbar.notify("Something went wrong.");
      return of([] as ReadonlyArray<any>);
    });
  }
}
