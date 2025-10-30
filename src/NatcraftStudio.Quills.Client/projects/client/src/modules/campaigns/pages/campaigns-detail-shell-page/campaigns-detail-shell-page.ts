import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, QuickLinkWidgetModel, DropdownWidgetModel, IUpdatableToolbarFacadeService } from '@nat/ui';


@Component({
  selector: 'nat-campaigns-detail-shell-page',
  imports: [
    CommonModule,
    RouterModule
  ],
  templateUrl: './campaigns-detail-shell-page.html',
  styleUrl: './campaigns-detail-shell-page.scss',
})
export class CampaignsDetailShellPage {
  readonly infobarFacade = 
        inject<IUpdatableToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  ngOnInit() {
    console.log('On Campaign Detail Shell Page')

    this.infobarFacade.patchModel({
      widgets: [
        new DropdownWidgetModel(
          "dropdownWidgetId1",
          ["The Lord Of the Rings", "Path of Wildeborne"]
        ),

        new DropdownWidgetModel(
          "dropdownWidgetId2",
          ["The Lord Of the Rings", "Path of Wildeborne"]
        ),
      ]
    })
  }
}
