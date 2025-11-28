import { inject, Injectable } from "@angular/core";
import {
  CAMPAIGN_API_BASE_URL,
  CampaignApiClient,
  CampaignRequirementResponse,
  CampaignResponse,
  MemberResponse,
  PagedCampaignResponse
} from "../../../apis/game/campaigns";
import { Observable, Subject, of } from "rxjs";
import { HttpClient } from "@angular/common/http";
import { shareReplay, startWith, switchMap, tap } from "rxjs/operators";
import { CampaignRequestModel } from "../forms/campaign/campaign.model";
import { LocalCache } from "@nat/utils";

@Injectable({ providedIn: 'root' })
export class CampaignProxy {
  private client = inject(CampaignApiClient);
  private httpClient = inject(HttpClient);
  private apiUrl = inject(CAMPAIGN_API_BASE_URL);
  
  private camapaignCache = new LocalCache<string, CampaignResponse>();
  private allCampaigns = new LocalCache<string, PagedCampaignResponse>();
  private pagedCache = new LocalCache<string, PagedCampaignResponse>();
  private requirementsCache = new LocalCache<string, CampaignRequirementResponse>();
  private membersCache = new LocalCache<string, ReadonlyArray<MemberResponse>>();

  getCampaignRequirements(id: string): Observable<CampaignRequirementResponse> {
    return this.requirementsCache.get(id, () => this.client.getCampaignRequirementsEndpoint(id))
  }

  getCampaigns(pageSize: number, currentPage: number): Observable<PagedCampaignResponse> {
    const key = `${pageSize}_${currentPage}`;
    return this.pagedCache.get(key, () => this.client.getCampaignsEndpoint(pageSize, currentPage))
  }

  getAllCampaigns(pageSize: number = 100, currentPage: number = 1): Observable<PagedCampaignResponse> {
     const key = `${pageSize}_${currentPage}`
     return this.allCampaigns.get(key, () => this.client.getCampaignsEndpoint(pageSize, currentPage))
  }

  getCampaignById(id: string): Observable<CampaignResponse> {
    return this.camapaignCache.get(id, () => this.client.getCampaignByIdEndpoint(id))
  }

  getCampaignMembers(id: string): Observable<ReadonlyArray<MemberResponse>> {
    return this.membersCache.get(id, () => this.client.getCampaignMembersEndpoint(id));
  }

  createCampaign(model: CampaignRequestModel): Observable<string> {
    const formData = new FormData();
    formData.append("Title", model.title);
    formData.append("Synopsis", model.synopsis);
    formData.append("Tags", model.tags);
    formData.append("PictureFile", model.pictureFile);
    formData.append("Mode", String(model.mode.value));
    formData.append("Publication", String(model.publication.value));

    return this._sendCeateCampaignRequest(formData).pipe(
      tap(() => this.pagedCache.invalidate())
    );
  }

  editCampaign(campaignId: string, model: CampaignRequestModel): Observable<string> {
    const formData = new FormData();
    formData.append("Title", model.title);
    formData.append("Synopsis", model.synopsis);
    formData.append("Tags", model.tags);
    formData.append("Mode", String(model.mode.value));
    formData.append("Publication", String(model.publication.value));

    if (model.pictureFile) {
      formData.append("PictureFile", model.pictureFile);
    }

    return this._sendUpdateCampaignRequest(campaignId, formData).pipe(
      tap(() =>{
          this.pagedCache.invalidate()
          this.allCampaigns.invalidate()
          this.requirementsCache.invalidate()
      }),
    );
  }

  invalidateCampaignsCache(): void {
    this.pagedCache.invalidate()
    this.allCampaigns.invalidate()
  }

  private _sendCeateCampaignRequest(request: FormData): Observable<string> {
    return this.httpClient.post<string>(`${this.apiUrl}/campaigns`, request);
  }

  private _sendUpdateCampaignRequest(campaignId: string, request: FormData): Observable<string> {
    return this.httpClient.patch<string>(`${this.apiUrl}/campaigns/${campaignId}/update`, request);
  }
}