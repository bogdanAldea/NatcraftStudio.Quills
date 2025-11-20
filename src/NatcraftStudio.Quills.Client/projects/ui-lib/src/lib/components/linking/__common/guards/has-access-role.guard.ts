import { inject } from "@angular/core";
import { CanActivateFn } from "@angular/router"
import { IUserProxy, RoutingContextService, USER_PROXY, UserViewModel } from "@nat/utils";
import { map, of } from "rxjs";

export const hasAccessRoleGuard: CanActivateFn  = (route, state) => {
    const userProxy = inject<IUserProxy>(USER_PROXY);
    
    const campaignId = route.params['campaignId'];
    const roles = route.data["accessRole"] as number[];

    if (!campaignId && !roles)
        return of(true)

    const canAccess$ = userProxy.getUserContext().pipe(
        map((user: UserViewModel) => {
            const member = user.members.find(member => member.campaignId === campaignId);
            
            if (member)
                return roles.includes(member?.memberRole.value)
            return false;
        })
    )
    
    return canAccess$;
}