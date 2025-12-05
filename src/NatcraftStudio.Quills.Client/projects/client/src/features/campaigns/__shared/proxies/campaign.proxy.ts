import { Observable, tap } from "rxjs";
import { CAMPAIGN_API_BASE_URL, CampaignApiClient, CampaignRequirementResponse, CampaignResponse, PagedCampaignResponse } from "../../../../apis/game/campaigns";
import { ICampaignProxy } from "../../../../core/proxies/campaign-proxy/campaign-proxy.abstract";
import { inject, Injectable, model } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Store } from "../../../../core/caching/store.cache";
import { CampaignRequestModel } from "../models/campaign.model";

@Injectable({ providedIn: 'root' })
export class CampaignProxy implements ICampaignProxy {
    private client = inject(CampaignApiClient);
    private apiUrl = inject(CAMPAIGN_API_BASE_URL);
    private httpClient = inject(HttpClient);

    private campaign = new Store<string, CampaignResponse>();
    private campaigns = new Store<string, PagedCampaignResponse>();
    private allCampaigns = new Store<string, PagedCampaignResponse>();
    private requirements = new Store<string, CampaignRequirementResponse>();

    getCampaignRequirements(id: string): Observable<CampaignRequirementResponse> {
        return this.requirements.get(id, () => this.client.getCampaignRequirementsEndpoint(id))
    }

    getCampaignById(id: string): Observable<CampaignResponse> {
        return this.campaign.get(id, () => this.client.getCampaignByIdEndpoint(id))
    }

    getCampaigns(pageSize: number, currentPage: number): Observable<PagedCampaignResponse> {
        const key = `${pageSize}_${currentPage}`
        return this.campaigns.get(key, () => this.client.getCampaignsEndpoint(pageSize, currentPage))
    }

    getAllCampaigns(): Observable<PagedCampaignResponse> {
        const key = "ALL_CAMPAIGNS";
        return this.allCampaigns.get(key, () => this.client.getCampaignsEndpoint(100, 1))
    }

    createCampaign(request: CampaignRequestModel): Observable<string> {
        const formData = this._mapRequestToFormData(request);
    
        return this._sendCeateCampaignRequest(formData).pipe(
          tap(() => {
            this.campaigns.invalidate()
            this.allCampaigns.invalidate()
            this.requirements.invalidate()
          })
        );
    }

    editCampaign(id: string, request: CampaignRequestModel): Observable<string> {
        const formData = this._mapRequestToFormData(request);

        return this._sendUpdateCampaignRequest(id, formData).pipe(
            tap(() =>{
                this.campaigns.invalidate()
                this.allCampaigns.invalidate()
                this.requirements.invalidate()
            }),
        );
    }

    invalidateCampaignsCache(): void {
        this.campaigns.invalidate()
    }

    private _sendCeateCampaignRequest(request: FormData): Observable<string> {
        return this.httpClient.post<string>(`${this.apiUrl}/campaigns`, request);
    }

    private _sendUpdateCampaignRequest(campaignId: string, request: FormData): Observable<string> {
        return this.httpClient.patch<string>(`${this.apiUrl}/campaigns/${campaignId}/update`, request);
    }

    private _mapRequestToFormData(request: CampaignRequestModel): FormData {
        const formData = new FormData();

        formData.append("Title", request.title);
        formData.append("Synopsis", request.synopsis);
        formData.append("Tags", request.tags);
        formData.append("Mode", String(request.mode.value));
        formData.append("Publication", String(request.publication.value));

        if (request.pictureFile) {
            formData.append("PictureFile", request.pictureFile);
        }

        return formData;
    }


}