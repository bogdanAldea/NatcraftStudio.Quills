import { inject, Injectable } from "@angular/core";
import { IUserFacade } from "./user.facade.abstract";
import { combineLatest, forkJoin, map, Observable, OperatorFunction } from "rxjs";
import { UserContextModel } from "./user.facade.model";
import { MEMBER_PROXY } from "../../proxies/member-proxy/member-proxy.token";
import { PLAYER_PROXY } from "../../proxies/player-proxy/player-proxy.token";
import { ACCOUNT_PROXY } from "../../proxies/account-proxy/account-proxy.token";
import { Store } from "../../caching/store.cache";

@Injectable({providedIn: 'root'})
export class UserFacade implements IUserFacade {
    private readonly memberProxy = inject(MEMBER_PROXY);
    private readonly playerProxy = inject(PLAYER_PROXY);
    private readonly accountProxy = inject(ACCOUNT_PROXY);

    private readonly userContext = new Store<string, Readonly<UserContextModel>>();
    
    getUserContext(): Observable<UserContextModel> {
        const key = "USER_CONTEXT_MODEL";
        return this.userContext.get(key, () => this._buildUserContextModel());
    }

    private _buildUserContextModel(): Observable<Readonly<UserContextModel>> {
        const members$ = this.memberProxy.getProfilesForUser();
        const players$ = this.playerProxy.getProfilesForUser();
        const account$ = this.accountProxy.getAccountForUser();

        return combineLatest([members$, players$, account$])
            .pipe(
                map(([members, players, account]) => ({
                    members: members ,
                    players: players,
                    account: account
                }))
            )
    }
}