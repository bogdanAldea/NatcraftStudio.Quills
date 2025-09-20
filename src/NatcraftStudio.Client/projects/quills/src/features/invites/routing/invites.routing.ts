import { Route } from "@angular/router";
import { UserInviteListPage } from "../pages/user-invite-list-page/user-invite-list-page";
import { CampaignInviteListPage } from "../pages/campaign-invite-list-page/campaign-invite-list-page";
import { CampaignInviteSendPage } from "../pages/campaign-invite-send-page/campaign-invite-send-page";

export const USER_INVITE_ROUTES: Route[] = [
    {
        path: '',
        component: UserInviteListPage
    }
]

export const CAMPAIGN_INVITE_ROUTES: Route[] = [
    {
        'path': 'sent',
        component: CampaignInviteListPage
    },

    {
        path: 'new',
        component: CampaignInviteSendPage
    }
]