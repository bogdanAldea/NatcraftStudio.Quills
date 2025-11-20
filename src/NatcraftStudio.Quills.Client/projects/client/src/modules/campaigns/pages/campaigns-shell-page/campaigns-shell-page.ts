import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IToolbarFacadeService, InfobarViewModel, INFOBAR_FACADE, DropdownWidgetModel, QuickLinkWidgetModel, WidgetServiceBus, NavLinkContext, DialogLinkContext, DialogTemplate, DelegateLinkContext, IGroup, Group } from '@nat/ui';
import { CampaignProxy } from '../../proxies/campaign.proxy';
import { CampaignListLinkGroup } from '../../links/campaign-list.links';
import { CampaignListLinkNavigationContext } from '../../links/campaign-list.context';
import { UserProxy } from '../../../../authentication/user.proxy';
import { Observable, tap } from 'rxjs';
import { RoutingContextService, UserViewModel } from '@nat/utils';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'nat-campaigns-shell-page',
  imports: [
    CommonModule,
    RouterModule
  ],
  providers: [
    CampaignListLinkGroup,
    RoutingContextService,
  ],
  templateUrl: './campaigns-shell-page.html',
  styleUrl: './campaigns-shell-page.scss',
})
export class CampaignsShellPage {
  readonly infobarFacade = inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  readonly dropdownWidgerBus = inject(WidgetServiceBus);
  readonly proxy = inject(CampaignProxy);
  readonly userProxy = inject(UserProxy);
  readonly campaignListGroup = inject(CampaignListLinkGroup);
  readonly routingContextService = inject(RoutingContextService);

  user$: Observable<UserViewModel> | undefined;

  ngOnInit() {
    this.routingContextService.deepestRoute();
    const params = this.routingContextService.collectParams();
    const routeContext = this.routingContextService.getRouteContext(params);
    this.routingContextService.setParamsToStore(params);
    this.routingContextService.setDataToStore();

    this.user$ =this.userProxy.getUserContext()
      .pipe(
        tap((user: UserViewModel) => {
          const context = new CampaignListLinkNavigationContext([this.campaignListGroup.group()], "Campaign List", routeContext, user)
          const groups = context.getGroups();

          groups.forEach(group => {
            this.infobarFacade.setModel({
                widgets: [
                  new QuickLinkWidgetModel(
                    group.id,
                    group.label,
                    group.links
                  )
                ]
            })
         })
        })
      )

    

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
