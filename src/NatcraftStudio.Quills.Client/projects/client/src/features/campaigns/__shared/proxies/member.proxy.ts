import { inject, Injectable } from "@angular/core";
import { IMemberProxy } from "../../../../core/proxies/member-proxy/member-proxy.abstract";
import { Observable } from "rxjs";
import { CampaignApiClient, MemberResponse } from "../../../../apis/game/campaigns";
import { Store } from "../../../../core/caching/store.cache";

@Injectable({providedIn: 'root'})
export class MemberProxy implements IMemberProxy {
    private client = inject(CampaignApiClient);

    private allMembers = new Store<string, ReadonlyArray<MemberResponse>>();
    private userMembers = new Store<string, ReadonlyArray<MemberResponse>>();
    
    getCampaignMembers(campaignId: string): Observable<ReadonlyArray<MemberResponse>> {
        return this.allMembers.get(campaignId, () => this.client.getCampaignMembersEndpoint(campaignId));
    }

    getProfilesForUser(): Observable<ReadonlyArray<MemberResponse>> {
        const key = "USER_MEMBER_PROFILES";
        return this.userMembers.get(key, () => this.client.getUserMemberProfiles());
    }
}