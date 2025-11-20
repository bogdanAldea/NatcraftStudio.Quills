import { inject, Injectable } from "@angular/core";
import { UserProxy } from "./user.proxy";
import { RouteContext } from "@nat/utils";

@Injectable({providedIn: 'root'})
export class UserContext {
    private readonly userProxy = inject(UserProxy);
    // private readonly navigationSystem = inject(NavigationSystemService);

    setNavigationSystemContexts(routeContext: RouteContext) {
        return this.userProxy.getUserContext()
            .pipe(
                // tap(user => {
                //     const roles: MemberRole[] = user.members.map(member => ({campaignId: member.campaignId, role: member.memberRole.value}));
                //     this.navigationSystem.clearContexts();
                //     this.navigationSystem.registerContext(new MainGroupNavigationContext(sidebarLinkGroups, LinkGroupSet.Main, routeContext, roles));
                //     this.navigationSystem.registerContext(new CampaignGroupNavigationContext(sidebarLinkGroups, LinkGroupSet.Campaign, routeContext, roles));
                // })
            )
    }
}