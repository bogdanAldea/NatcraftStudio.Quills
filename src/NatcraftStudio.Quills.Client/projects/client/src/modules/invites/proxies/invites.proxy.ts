import { inject, Injectable } from "@angular/core";
import { CampaignApiClient, InviteRequirementResponse, NewInviteRequest, PagedReceivedInviteResponse, PagedSentInviteResponse, SentInviteResponse } from "../../../apis/game/campaigns";
import { LocalCache } from "@nat/utils";
import { Observable, tap } from "rxjs";

@Injectable({providedIn: 'root'})
export class InvitesProxy {
    private client = inject(CampaignApiClient)
    private inviteRequirementsCache = new LocalCache<string, InviteRequirementResponse>();
    private sentInvitesCache = new LocalCache<string, PagedSentInviteResponse>();
    private receivedInvitesCache = new LocalCache<string, PagedReceivedInviteResponse>;

    getInviteRequirements(campaignId: string): Observable<InviteRequirementResponse> {
        return this.inviteRequirementsCache.get(campaignId, () => this.client.getInviteRequirementsEndpoint(campaignId))
    }

    getSentInvites(campaignId: string, pageSize: number, currentPage: number) {
        const key = `${campaignId}-${pageSize}-${currentPage}`;
        return this.sentInvitesCache.get(key, () => this.client.getSendInvitesEndpoint(campaignId, pageSize, currentPage));
    }

    getReceivedInvites(pageSize: number, currentPage: number) {
        const key = `${pageSize}-${currentPage}`;
        return this.receivedInvitesCache.get(key, () => this.client.getReceivedInvitesEndpoint(pageSize, currentPage));
    }

    sendInvite(campaignId: string, model: NewInviteRequest): Observable<string> {
        return this.client.sendInviteForCampaignEndpoint(campaignId, model)
            .pipe(tap(() => this.invalidate()));
    }

    acceptInvite(campaignId: string, inviteId: string) {
        return this.client.acceptInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate()));
    }

    declineInvite(campaignId: string, inviteId: string) {
        return this.client.declineInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate()));
    }

    resendInvite(campaignId: string, inviteId: string) {
        return this.client.resendInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate()));
    }

    retractInvite(campaignId: string, inviteId: string) {
        return this.client.retractInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate()));;
    }

    invalidate(): void {
        this.sentInvitesCache.invalidate()
    }
}