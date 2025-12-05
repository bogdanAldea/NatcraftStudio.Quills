import { Observable } from "rxjs";
import { CampaignRequirementResponse, CampaignResponse, PagedCampaignResponse } from "../../../apis/game/campaigns";
import { CampaignRequestModel } from "../../../modules/campaigns/forms/campaign/campaign.model";

export interface ICampaignProxy {
    getCampaignRequirements(id: string): Observable<CampaignRequirementResponse>;

    getCampaignById(id: string): Observable<CampaignResponse>;

    getCampaigns(pageSize: number, currentPage: number): Observable<PagedCampaignResponse>;

    getAllCampaigns(): Observable<PagedCampaignResponse>;

    createCampaign(request: CampaignRequestModel): Observable<string>;

    editCampaign(id: string, request: CampaignRequestModel): Observable<string>;

    invalidateCampaignsCache(): void;
}