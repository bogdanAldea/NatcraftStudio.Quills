import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, ExecutableLink, NavigationalLink, QuickLinkWidgetModel, DropdownWidgetModel } from '@nat/ui';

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
        inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  ngOnInit() {
    console.log('On Campaign Detail Shell Page')

    this.infobarFacade.setModel({
      widgets: [
        new DropdownWidgetModel(
          "dropdownWidgetId",
          ["The Lord Of the Rings", "Path of Wildeborne"]
        ),

        new QuickLinkWidgetModel(
          "quickLinksWidgetId",
          [
            NavigationalLink.createNotScoped(
              "1",
              "icon-add",
              "Edit Campaign",
              "new",
              undefined,
              "Define the core identity of your campaign including its title."
            ),

            NavigationalLink.createNotScoped(
              "2",
              "icon-search",
              "Search Campaign",
              "",
              undefined,
              "Define the core identity of your campaign including its title."
            ),

            new ExecutableLink(
              "3",
              "icon-filters",
              "Filters",
              () => console.log(),
              "Define the core identity of your campaign including its title."
            ),

            NavigationalLink.createNotScoped(
              "4",
              "icon-bin",
              "Deleted",
              "",
              undefined,
              "Define the core identity of your campaign including its title."
            )
          ]
        ),

        new DropdownWidgetModel(
          "dropdownWidgetId",
          ["The Lord Of the Rings", "Path of Wildeborne"]
        ),
      ]
    })
  }

  ngOnDestroy() {}
  }
