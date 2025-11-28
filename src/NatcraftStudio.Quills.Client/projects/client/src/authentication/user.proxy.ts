import { inject, Injectable } from "@angular/core";
import { CampaignApiClient, MemberResponse } from "../apis/game/campaigns";
import { PlayerApiClient, PlayerResponse } from "../apis/game/players";
import { AccountApiClient, AccountResponse } from "../apis/system/accounts";
import { LocalCache } from "@nat/utils";
import { forkJoin, map, Observable } from "rxjs";

@Injectable({providedIn: 'root'})
export class UserProxy {
    private readonly campaignClient = inject(CampaignApiClient);
    private readonly accountClient = inject(AccountApiClient);
    private readonly playerClient = inject(PlayerApiClient);
    private readonly userContext = new LocalCache<string, UserViewModel>();

    getUserContext(): Observable<UserViewModel> {
        const key = "USER_VIEW_MODEL";

        const members$ = this.campaignClient.getUserMemberProfiles();
        const players$ = this.playerClient.getPlayerProfilesForUserEndpoint();
        const account$ = this.accountClient.getAccountEndpoint();

        const request$ = forkJoin([members$, players$, account$])
            .pipe(
                map(([members, players, account]) => ({
                    members: members,
                    players: players,
                    account: account
                } satisfies UserViewModel))
            )

        return this.userContext.get(key, () => request$)
    }

    getAccountsByIdentityIds(ids: string[]) {
        return this.accountClient.getAccountsByIdentityIdsEndpoint(ids);
    }
}

export interface UserViewModel {
    account: AccountResponse;
    members: MemberResponse[];
    players: PlayerResponse[];
}