import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, QuickLinkWidgetModel, WidgetServiceBus, NavLinkContext, DialogLinkContext, DialogTemplate } from '@nat/ui';
import { Subscription } from 'rxjs';

@Component({
  selector: 'nat-campaigns-shell-page',
  imports: [RouterModule],
  templateUrl: './campaigns-shell-page.html',
  styleUrl: './campaigns-shell-page.scss',
})
export class CampaignsShellPage {
  private sub = new Subscription();

  readonly infobarFacade = 
      inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  readonly dropdownWidgerBus = 
      inject(WidgetServiceBus)

  ngOnInit() {
    this.infobarFacade.setModel({
      widgets: [
        new DropdownWidgetModel(
          "campaignSelectorChannel",
          ["The Lord Of the Rings", "Path of Wildeborne"]
        ),

        new DropdownWidgetModel(
          "librarySelectorChannel",
          ["Pantheon", "Lords"]
        ),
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
            )
          ]
        ),

        new QuickLinkWidgetModel(
          "quickLinksWidgetId2",
          "Asset",
          [
            NavLinkContext.createQuickLinkContext(
              [],
              "New Campaign",
              "icon-add",
              "Define the core identity of your campaign including its title.",
              { route: "new" } 
            ),

            NavLinkContext.createQuickLinkContext(
              [],
              "Search Campaign",
              "icon-search",
              "Define the core identity of your campaign including its title.",
              { route: "" } 
            ),

            DialogLinkContext.createQuickLinkContext(
              [],
              "Search",
              "icon-search",
              "Define the core identity of your campaign including its title.",
              {
                component: DialogTemplate,
                data: ""
              }
            )
          ]
        )
      ]
    })

    this.dropdownWidgerBus.selected$('campaignSelectorChannel').subscribe(x => {
        console.log('selected X', x)
    })

    this.dropdownWidgerBus.selected$('librarySelectorChannel').subscribe(x => {
        console.log('selected X', x)
    })

    this.dropdownWidgerBus.selected$('dialogChannel').subscribe(x => {
        console.log('selected X', x)
    })

    // this.sub.add(
    //   this.dropdownWidgerBus.selected$('campaignSelectorChannel').subscribe(x => {
    //     console.log('selected X', x)
    //   })
    // )
  }

  // ngOnDestroy() {}
}
