import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, QuickLinkWidgetModel, NavigationalLink, ExecutableLink } from '@nat/ui';

@Component({
  selector: 'nat-campaigns-shell-page',
  imports: [RouterModule],
  templateUrl: './campaigns-shell-page.html',
  styleUrl: './campaigns-shell-page.scss',
})
export class CampaignsShellPage {
  readonly infobarFacade = 
      inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  ngOnInit() {
    console.log('On Campaign Shell pAge')

    this.infobarFacade.setModel({
      widgets: [
        // new DropdownWidgetModel(
        //   "dropdownWidgetId",
        //   ["The Lord Of the Rings", "Path of Wildeborne"]
        // ),

        new QuickLinkWidgetModel(
          "quickLinksWidgetId",
          [
            NavigationalLink.createNotScoped(
              "1",
              "icon-add",
              "New Campaign",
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
        )
      ]
    })
  }

  ngOnDestroy() {}
}
