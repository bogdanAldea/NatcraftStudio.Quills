import { Observable } from "rxjs";
import { PlayerResponse } from "../../../apis/game/players";

export interface IPlayerProxy {
    getProfilesForUser(): Observable<ReadonlyArray<PlayerResponse>>;
}