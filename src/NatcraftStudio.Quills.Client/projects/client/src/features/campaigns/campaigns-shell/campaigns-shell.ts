import { Component, inject } from '@angular/core';
import { IUserFacade } from '../../../core/auth/facades/user.facade.abstract';
import { INFOBAR_FACADE, InfobarViewModel, IToolbarFacadeService, QuickLinkWidgetModel } from '@nat/ui';
import { USER_FACADE } from '../../../core/auth/facades/user.facade.token';
import { RoutingContextService } from '@nat/utils';
import { CampaignListLinkGroup } from '../__shared/links/campaigns-shell/campaign-list.links';
import { UserContextModel } from '../../../core/auth/facades/user.facade.model';
import { Observable, tap } from 'rxjs';
import { CampaignListGroupNavigationContext } from '../__shared/links/campaigns-shell/campaign-list.context';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'nat-campaigns-shell',
  imports: [
    CommonModule,
    RouterModule
  ],
  providers: [
    CampaignListLinkGroup
  ],
  templateUrl: './campaigns-shell.html',
  styleUrl: './campaigns-shell.scss',
})
export class CampaignsShell {
private readonly infobarFacade = inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  private readonly userFacade = inject<IUserFacade>(USER_FACADE);
  private readonly routingContextService = inject(RoutingContextService);
  private readonly campaignListGroup = inject(CampaignListLinkGroup);

  public user$: Observable<UserContextModel> | undefined;

  ngOnInit() {
    const routeContext = this.routingContextService.getRouteContext();

    this.user$ = this.userFacade.getUserContext().pipe(
      tap((user: UserContextModel) => {
        const campaignListNavigationContext = new CampaignListGroupNavigationContext(routeContext, user, [this.campaignListGroup.group()], "Campaign List")
        campaignListNavigationContext.initBase();
        const groups = campaignListNavigationContext.getGroups();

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
  }
}
