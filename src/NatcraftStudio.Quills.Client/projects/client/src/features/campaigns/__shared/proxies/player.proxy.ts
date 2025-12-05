import { inject, Injectable } from "@angular/core";
import { IPlayerProxy } from "../../../../core/proxies/player-proxy/player-proxy.abstract";
import { Observable } from "rxjs";
import { PlayerApiClient, PlayerResponse } from "../../../../apis/game/players";
import { Store } from "../../../../core/caching/store.cache";

@Injectable({providedIn: 'root'})
export class PlayerProxy implements IPlayerProxy {
    private readonly client = inject(PlayerApiClient);

    private readonly players = new Store<string, ReadonlyArray<PlayerResponse>>(); 
    
    getProfilesForUser(): Observable<ReadonlyArray<PlayerResponse>> {
        const key = "USER_PLAYER_PROFILES";
        return this.players.get(key, () => this.client.getPlayerProfilesForUserEndpoint());
    }
}