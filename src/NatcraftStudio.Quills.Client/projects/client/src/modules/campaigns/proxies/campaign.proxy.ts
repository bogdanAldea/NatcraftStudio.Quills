import { inject, Injectable } from "@angular/core";
import { CampaignApiClient, CampaignRequirementResponse, CampaignResponse, PagedCampaignResponse } from "../../../apis/game/campaigns";
import { CampaignRequestModel } from "../forms/campaign.model";
import { environment } from "../../../environments/environment.development";
import { Observable, shareReplay } from "rxjs";
import { HttpClient } from "@angular/common/http";


@Injectable({ providedIn: 'root' })
export class CampaignProxy {
    client: CampaignApiClient = inject(CampaignApiClient);
    httpClient: HttpClient = inject(HttpClient);
    apiUrl: string = environment.apiUrl;

    private pagedCache = new Map<string, Observable<PagedCampaignResponse>>();

    getCampaignRequirements(): Observable<CampaignRequirementResponse> {
        return this.client.getCampaignRequirementsEndpoint();
    }

    getCampaigns(pageSize: number, currentPage: number): Observable<PagedCampaignResponse> {
        const key = `${pageSize}_${currentPage}`;
        const cached$ = this.pagedCache.get(key);
        if (cached$) return cached$;

        const req$ = this.client.getCampaignsEndpoint(pageSize, currentPage).pipe(
        shareReplay({ bufferSize: 1, refCount: true })
        );

        this.pagedCache.set(key, req$);
        return req$;
    }

    getCampaignById(id: string) {
        return this.client.getCampaignByIdEndpoint(id);
    }

    createCampaign(model: CampaignRequestModel): Observable<string> {
        const formData = new FormData();

        formData.append("Title", model.title);
        formData.append("Synopsis", model.synopsis);
        formData.append("Tags", model.tags);
        formData.append("PictureUrl", model.pictureUrl);
        formData.append("PictureFile", model.pictureFile);
        formData.append("Mode", String(model.mode.value));
        formData.append("Publication", String(model.publication.value));

        return this.httpClient.post<string>(`${this.apiUrl}/campaigns`, formData);
    }
}