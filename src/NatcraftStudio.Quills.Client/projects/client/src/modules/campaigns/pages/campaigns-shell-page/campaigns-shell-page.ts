import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, QuickLinkWidgetModel, WidgetServiceBus, NavLinkContext, DialogLinkContext, DialogTemplate, DelegateLinkContext } from '@nat/ui';
import { CampaignProxy } from '../../proxies/campaign.proxy';

@Component({
  selector: 'nat-campaigns-shell-page',
  imports: [RouterModule],
  templateUrl: './campaigns-shell-page.html',
  styleUrl: './campaigns-shell-page.scss',
})
export class CampaignsShellPage {
  readonly infobarFacade = inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  readonly dropdownWidgerBus = inject(WidgetServiceBus);
  readonly proxy = inject(CampaignProxy);

  ngOnInit() {
    this.infobarFacade.setModel({
      widgets: [
        // new QuickLinkWidgetModel(
        //   "quickLinksWidgetId",
        //   "Campaign",
        //   [
        //     NavLinkContext.createQuickLinkContext(
        //       [],
        //       "New Campaign",
        //       "icon-add",
        //       "Define the core identity of your campaign including its title.",
        //       { route: "main/campaigns/new" } 
        //     ),

        //     NavLinkContext.createQuickLinkContext(
        //       [],
        //       "Search Campaign",
        //       "icon-search",
        //       "Define the core identity of your campaign including its title.",
        //       { route: "" } 
        //     ),

        //     DelegateLinkContext.createQuickLink(
        //       [],
        //       "Refresh",
        //       "icon-refresh",
        //       "Define the core identity of your campaign including its title.",
        //       { delegate: () => this.proxy.invalidateCampaignsCache() } 
        //     ),

        //     NavLinkContext.createQuickLinkContext(
        //       [],
        //       "Deleted",
        //       "icon-bin",
        //       "Define the core identity of your campaign including its title.",
        //       { route: "deleted" } 
        //     )
        //   ]
        // ),
      ]
    })

    this.dropdownWidgerBus.selected$('dialogChannel').subscribe(x => {
    })
  }
}
