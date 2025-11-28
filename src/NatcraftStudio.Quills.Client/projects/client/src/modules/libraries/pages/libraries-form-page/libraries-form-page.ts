import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { DropdownHelper, DropdownItem, FormFieldTemplate, WidgetServiceBus } from '@nat/ui';
import { LibraryProxy } from '../../proxies/library.proxy';
import { RouteContext, RouteDataStore, RouteParamStore, RoutingContextService } from '@nat/utils';
import { ActivatedRoute } from '@angular/router';
import { combineLatest, distinctUntilChanged, filter, map, MonoTypeOperatorFunction, Observable, OperatorFunction, switchMap, tap } from 'rxjs';
import { LibraryRequirementsResponse } from '../../../../apis/catalog/library';
import { LibraryForm } from '../../forms/library.form';
import { CampaignProxy } from '../../../campaigns/proxies/campaign.proxy';

@Component({
  selector: 'nat-libraries-form-page',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    //------------------------
    FormFieldTemplate,
    //------------------------
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule
  ],
  templateUrl: './libraries-form-page.html',
  styleUrl: './libraries-form-page.scss',
})
export class LibrariesFormPage {
  readonly libraryProxy = inject(LibraryProxy);
  readonly campaignProxy = inject(CampaignProxy);
  readonly dropdownWidgerBus = inject(WidgetServiceBus);
  readonly params = inject(RouteParamStore);
  readonly dataStore = inject(RouteDataStore);
  readonly route = inject(ActivatedRoute);
  readonly routing = inject(RoutingContextService)

  readonly dropdownHelper = DropdownHelper;

  form: LibraryForm | undefined;
  routeContext!: RouteContext;
  data: Observable<LibraryRequirementsResponse> | undefined;
  publicationOptions: any[] = [];
  privacyOptions: any[] = [];

  ngOnInit() {
    const params = this.routing.collectParams();
    this.routeContext = this.routing.getRouteContext(params, this.route);

    if (this.routeContext.data['isEditMode']) {
      this.data = this._selectedLibraryId$().pipe(
        this._getLibraryRequirements$(),
        this._setProperties()
      )
    }

    else {
      this.data = this.libraryProxy.getLibraryRequirements('')
        .pipe(this._setProperties())
    }
  }

  private _selectedLibraryId$(): Observable<string> {
    return this.dropdownWidgerBus
      .selected$(WidgetServiceBus.LIBRARY_SELECTOR_CHANNEL)
      .pipe(
        filter((item): item is DropdownItem => !!item && !!item.id),
        map(item => item.id),
        distinctUntilChanged()
      );
  }

  private _selectedCampaignId$(): Observable<string> {
    return this.dropdownWidgerBus
      .selected$(WidgetServiceBus.CAMPAIGN_SELECTOR_CHANNEL)
      .pipe(
        filter((item): item is DropdownItem => !!item && !!item.id),
        map(item => item.id),
        distinctUntilChanged()
      );
  }

  private _getLibraryRequirements$(): OperatorFunction<string, LibraryRequirementsResponse> {
    return switchMap((libraryId: string) => this.libraryProxy.getLibraryRequirements(libraryId))
  }

  private _setProperties(): MonoTypeOperatorFunction<LibraryRequirementsResponse> {
    return tap((requirements: LibraryRequirementsResponse) => {
      this.form = new LibraryForm(requirements);
      this.publicationOptions = requirements.publicationRequirement.options,
      this.privacyOptions = requirements.privacyRequirement.options
    })
  }
}
