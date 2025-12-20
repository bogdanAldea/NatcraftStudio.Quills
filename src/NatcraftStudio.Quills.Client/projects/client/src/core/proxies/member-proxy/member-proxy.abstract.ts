import { Observable } from "rxjs";
import { MemberResponse } from "../../../apis/game/campaigns";

export interface IMemberProxy {
    getCampaignMembers(campaignId: string): Observable<ReadonlyArray<MemberResponse>>;
    getProfilesForUser(): Observable<ReadonlyArray<MemberResponse>>;
}