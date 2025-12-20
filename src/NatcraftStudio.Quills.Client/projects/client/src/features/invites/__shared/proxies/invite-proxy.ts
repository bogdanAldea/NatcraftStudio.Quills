import { inject, Injectable } from "@angular/core";
import { IInviteProxy, InvalidateStrategy } from "../../../../core/proxies/invite-proxy/invite-proxy.abstract";
import { Observable, tap } from "rxjs";
import { InviteRequirementResponse, PagedSentInviteResponse, PagedReceivedInviteResponse, NewInviteRequest, CampaignApiClient } from "../../../../apis/game/campaigns";
import { Store } from "../../../../core/caching/store.cache";
import { B } from "@angular/cdk/keycodes";

@Injectable()
export class InviteProxy implements IInviteProxy {
    private readonly client = inject(CampaignApiClient);

    private readonly inviteRequirements = new Store<string, InviteRequirementResponse>();
    private readonly inbox = new Store<string, PagedReceivedInviteResponse>();
    private readonly outbox = new Store<string, PagedSentInviteResponse>();

    getInviteRequirements(campaignId: string): Observable<InviteRequirementResponse> {
        return this.inviteRequirements.get(campaignId, () => this.client.getInviteRequirementsEndpoint(campaignId))
    }
    getSentInvites(campaignId: string, pageSize: number, currentPage: number): Observable<PagedSentInviteResponse> {
        const key = `${campaignId}-${pageSize}-${currentPage}`;
        return this.outbox.get(key, () => this.client.getSendInvitesEndpoint(campaignId, pageSize, currentPage));
    }
    getReceivedInvites(pageSize: number, currentPage: number): Observable<PagedReceivedInviteResponse> {
        const key = `${pageSize}-${currentPage}`;
        return this.inbox.get(key, () => this.client.getReceivedInvitesEndpoint(pageSize, currentPage));
    }
    sendInvite(campaignId: string, model: NewInviteRequest): Observable<string> {
        return this.client.sendInviteForCampaignEndpoint(campaignId, model)
            .pipe(tap(() => this.invalidate(InvalidateStrategy.All)));
    }
    acceptInvite(campaignId: string, inviteId: string): Observable<string> {
        return this.client.acceptInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate(InvalidateStrategy.All)));
    }
    declineInvite(campaignId: string, inviteId: string): Observable<string> {
        return this.client.declineInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate(InvalidateStrategy.All)));
    }
    resendInvite(campaignId: string, inviteId: string): Observable<string> {
        return this.client.resendInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate(InvalidateStrategy.All)));
    }
    retractInvite(campaignId: string, inviteId: string): Observable<string> {
        return this.client.retractInviteForCampaignEndpoint(campaignId, inviteId)
            .pipe(tap(() => this.invalidate(InvalidateStrategy.All)));
    }

    invalidate(strategy: InvalidateStrategy): void {
        switch (strategy) {
            case InvalidateStrategy.Inbox:
                this.inbox.invalidate();
                break;
            case InvalidateStrategy.Outbox:
                this.outbox.invalidate();
                break;
            case InvalidateStrategy.All:
                this.inbox.invalidate();
                this.outbox.invalidate();
                break;
            default:
                throw new Error("Invalid case of invite invalidation strategy");
        }
    }
}