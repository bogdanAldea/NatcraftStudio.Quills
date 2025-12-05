import { inject, Injectable } from "@angular/core";
import { DelegateLinkContext, Group, IGroup, Link, NavLinkContext } from "@nat/ui";
import { CampaignProxy } from "../../proxies/campaign.proxy";
import { CAMPAIGN_PROXY } from "../../../../../core/proxies/campaign-proxy/campaign-proxy.token";

@Injectable()
export class CampaignListLinkGroup {
    private readonly campaignProxy = inject(CAMPAIGN_PROXY);

    group(): IGroup {
        return new Group(
        "Campaign List",
        "Campaign",
        0,
        [
            new NavLinkContext(new Link(), "nav-link", { route: 'new' }).asQuickLink({
                permissions: [0, 1],
                icon: 'icon-add',
                label: 'New Campaign',
                description: "Create a brand new campaign and get your players together."
            }),

            new NavLinkContext(new Link(), "nav-link", { route: '' }).asQuickLink({
                permissions: [0, 1],
                icon: 'icon-search',
                label: 'Search Campaign',
                description: "Create a brand new campaign and get your players together."
            }),

            new DelegateLinkContext(new Link(), "delegate-link", { delegate: () => this.campaignProxy.invalidateCampaignsCache() }).asQuickLink({
                permissions: [0, 1],
                icon: 'icon-search',
                label: 'Refresh Campaigns',
                description: "Create a brand new campaign and get your players together."
            }),

            // new NavLinkContext(new Link(), "nav-link", { route: 'settings' }).asQuickLink({
            //     permissions: [0, 1],
            //     icon: 'icon-bin',
            //     label: 'Settings ',
            //     description: "Create a brand new campaign and get your players together."
            // }),
        ],
        [0, 1]
    )
    }
}