import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, QuickLinkWidgetModel, WidgetServiceBus, NavLinkContext, DialogLinkContext, DialogTemplate } from '@nat/ui';

@Component({
  selector: 'nat-campaigns-shell-page',
  imports: [RouterModule],
  templateUrl: './campaigns-shell-page.html',
  styleUrl: './campaigns-shell-page.scss',
})
export class CampaignsShellPage {
  readonly infobarFacade = inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  readonly dropdownWidgerBus = inject(WidgetServiceBus)

  ngOnInit() {
    this.infobarFacade.setModel({
      widgets: [
        new QuickLinkWidgetModel(
          "quickLinksWidgetId",
          "Campaign",
          [
            NavLinkContext.createQuickLinkContext(
              [],
              "New Campaign",
              "icon-add",
              "Define the core identity of your campaign including its title.",
              { route: "main/campaigns/new" } 
            ),

            NavLinkContext.createQuickLinkContext(
              [],
              "Search Campaign",
              "icon-search",
              "Define the core identity of your campaign including its title.",
              { route: "" } 
            ),

            NavLinkContext.createQuickLinkContext(
              [],
              "Refresh",
              "icon-refresh",
              "Define the core identity of your campaign including its title.",
              { route: "" } 
            ),

            NavLinkContext.createQuickLinkContext(
              [],
              "Deleted",
              "icon-bin",
              "Define the core identity of your campaign including its title.",
              { route: "deleted" } 
            )
          ]
        ),
      ]
    })

    this.dropdownWidgerBus.selected$('dialogChannel').subscribe(x => {
    })
  }
}
