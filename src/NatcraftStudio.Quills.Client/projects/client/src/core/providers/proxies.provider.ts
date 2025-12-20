import { Provider } from "@angular/core";
import { CampaignProxy } from "../../features/campaigns/__shared/proxies/campaign.proxy";
import { LibraryProxy } from "../../features/libraries/__shared/proxies/library.proxy";
import { CAMPAIGN_PROXY } from "../proxies/campaign-proxy/campaign-proxy.token";
import { LIBRARY_CAMPAIGN_PROXY, LIBRARY_PROXY } from "../proxies/library-proxy/library-proxy.token";
import { MEMBER_PROXY } from "../proxies/member-proxy/member-proxy.token";
import { MemberProxy } from "../../features/campaigns/__shared/proxies/member.proxy";
import { ACCOUNT_PROXY } from "../proxies/account-proxy/account-proxy.token";
import { AccountProxy } from "../../features/accounts/__shared/proxies/account.proxy";
import { PLAYER_PROXY } from "../proxies/player-proxy/player-proxy.token";
import { PlayerProxy } from "../../features/campaigns/__shared/proxies/player.proxy";
import { INVITE_PROXY } from "../proxies/invite-proxy/invite-proxy.token";
import { InviteProxy } from "../../features/invites/__shared/proxies/invite-proxy";
import { ASSET_PROXY } from "../proxies/asset-proxy/asset-proxy.token";
import { AssetProxy } from "../../features/assets/__shared/proxies/asset.proxy";
import { CampaignLibraryProxy } from "../../features/campaigns/__shared/proxies/library.proxy";
import { USER_PROXY } from "@nat/utils";
import { UserProxy } from "../../authentication/user.proxy";

export class ProxyProvider {
    public static provideServices(): Provider[] {
        return [
            this.provideUserProxy(),
            this.provideCampaignProxy(),
            this.provideMemberProxy(),
            this.provideLibraryProxy(),
            this.provideAccountProxy(),
            this.providePlayerProxy(),
            this.provideInviteProxy(),
            this.provideAssetProxy(),
            this.provideCampaignLibraryProxy(),
        ]
    }

    private static provideUserProxy(): Provider {
        return { provide: USER_PROXY, useClass: UserProxy}
    }

    private static provideCampaignProxy(): Provider {
        return { provide: CAMPAIGN_PROXY, useClass: CampaignProxy }
    }

    private static provideMemberProxy(): Provider {
        return { provide: MEMBER_PROXY, useClass: MemberProxy }
    }

    private static provideLibraryProxy(): Provider {
        return { provide: LIBRARY_PROXY, useClass: LibraryProxy }
    }

    private static provideAccountProxy(): Provider {
        return { provide: ACCOUNT_PROXY, useClass: AccountProxy }
    }

    private static providePlayerProxy(): Provider {
        return { provide: PLAYER_PROXY, useClass: PlayerProxy }
    }

    private static provideInviteProxy(): Provider {
        return { provide: INVITE_PROXY, useClass: InviteProxy }
    }

    private static provideAssetProxy(): Provider {
        return { provide: ASSET_PROXY, useClass: AssetProxy }
    }

    private static provideCampaignLibraryProxy(): Provider {
        return { provide: LIBRARY_CAMPAIGN_PROXY, useClass: CampaignLibraryProxy }
    }
}