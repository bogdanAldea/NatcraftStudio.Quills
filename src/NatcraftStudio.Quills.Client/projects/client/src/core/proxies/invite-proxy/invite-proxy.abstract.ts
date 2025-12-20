import { Observable } from "rxjs";
import { InviteRequirementResponse, NewInviteRequest, PagedReceivedInviteResponse, PagedSentInviteResponse } from "../../../apis/game/campaigns";

export enum InvalidateStrategy {
    Inbox,
    Outbox,
    All
}

export interface IInviteProxy {
    getInviteRequirements(campaignId: string): Observable<InviteRequirementResponse>;
    getSentInvites(campaignId: string, pageSize: number, currentPage: number): Observable<PagedSentInviteResponse>;
    getReceivedInvites(pageSize: number, currentPage: number): Observable<PagedReceivedInviteResponse>;
    sendInvite(campaignId: string, model: NewInviteRequest): Observable<string>;
    acceptInvite(campaignId: string, inviteId: string): Observable<string>;
    declineInvite(campaignId: string, inviteId: string): Observable<string>;
    resendInvite(campaignId: string, inviteId: string): Observable<string>;
    retractInvite(campaignId: string, inviteId: string): Observable<string>;
    invalidate(strategy: InvalidateStrategy): void;
}