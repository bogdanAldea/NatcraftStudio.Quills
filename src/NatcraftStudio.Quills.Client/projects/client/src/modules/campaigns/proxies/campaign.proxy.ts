// import { inject, Injectable } from "@angular/core";
// import { CampaignApiClient, CampaignRequirementResponse, CampaignResponse, PagedCampaignResponse } from "../../../apis/game/campaigns";
// import { CampaignRequestModel } from "../forms/campaign.model";
// import { environment } from "../../../environments/environment.development";
// import { Observable, of, shareReplay } from "rxjs";
// import { HttpClient } from "@angular/common/http";


// @Injectable({ providedIn: 'root' })
// export class CampaignProxy {
//     client: CampaignApiClient = inject(CampaignApiClient);
//     httpClient: HttpClient = inject(HttpClient);
//     apiUrl: string = environment.apiUrl;

//     private pagedCache = new Map<string, Observable<PagedCampaignResponse>>();

//     getCampaignRequirements(id: string): Observable<CampaignRequirementResponse> {
//         return this.client.getCampaignRequirementsEndpoint(id);
//     }

//     getCampaigns(pageSize: number, currentPage: number): Observable<PagedCampaignResponse> {
//         const key = `${pageSize}_${currentPage}`;
//         const cached$ = this.pagedCache.get(key);
//         if (cached$) return cached$;

//         const req$ = this.client.getCampaignsEndpoint(pageSize, currentPage).pipe(
//         shareReplay({ bufferSize: 1, refCount: true })
//         );

//         this.pagedCache.set(key, req$);
//         return req$;
//     }

//     getCampaignById(id: string): Observable<CampaignResponse> {
//         return this.client.getCampaignByIdEndpoint(id);
//     }

//     createCampaign(model: CampaignRequestModel): Observable<string> {
//         const formData = new FormData();

//         formData.append("Title", model.title);
//         formData.append("Synopsis", model.synopsis);
//         formData.append("Tags", model.tags);
//         formData.append("PictureFile", model.pictureFile);
//         formData.append("Mode", String(model.mode.value));
//         formData.append("Publication", String(model.publication.value));

//         return this.httpClient.post<string>(`${this.apiUrl}/campaigns`, formData);
//     }

//     editCampaign(campaignId: string, model: CampaignRequestModel): Observable<string> {
//         const formData = new FormData();

//         formData.append("Title", model.title);
//         formData.append("Synopsis", model.synopsis);
//         formData.append("Tags", model.tags);
//         formData.append("Mode", String(model.mode.value));
//         formData.append("Publication", String(model.publication.value));

//         if (model.pictureFile) {
//             formData.append("PictureFile", model.pictureFile);
//         }

//         return this.httpClient.patch<string>(`${this.apiUrl}/campaigns/${campaignId}/update`, formData);
//     }
// }


import { inject, Injectable } from "@angular/core";
import {
  CampaignApiClient,
  CampaignRequirementResponse,
  CampaignResponse,
  InviteRequirementResponse,
  NewInviteRequest,
  PagedCampaignResponse
} from "../../../apis/game/campaigns";
import { environment } from "../../../environments/environment.development";
import { Observable, Subject, of } from "rxjs";
import { HttpClient } from "@angular/common/http";
import { shareReplay, startWith, switchMap, tap } from "rxjs/operators";
import { CampaignRequestModel } from "../forms/campaign/campaign.model";

@Injectable({ providedIn: 'root' })
export class CampaignProxy {
  private client = inject(CampaignApiClient);
  private httpClient = inject(HttpClient);
  private apiUrl: string = environment.apiUrl;
  private refresh$ = new Subject<void>();
  private pagedCache = new Map<string, Observable<PagedCampaignResponse>>();

  getCampaignRequirements(id: string): Observable<CampaignRequirementResponse> {
    return this.client.getCampaignRequirementsEndpoint(id);
  }

  getInviteRequirements(campaignId: string): Observable<InviteRequirementResponse> {
    return this.client.getInviteRequirementsEndpoint(campaignId);
  }

  getCampaigns(pageSize: number, currentPage: number): Observable<PagedCampaignResponse> {
    const key = `${pageSize}_${currentPage}`;
    const cached$ = this.pagedCache.get(key);

    if (cached$) return cached$;

    const stream$ = this.refresh$.pipe(
      startWith(void 0),
      switchMap(() => this.client.getCampaignsEndpoint(pageSize, currentPage)),
      shareReplay({ bufferSize: 1, refCount: true })
    );

    this.pagedCache.set(key, stream$);
    return stream$;
  }

  getCampaignById(id: string): Observable<CampaignResponse> {
    return this.client.getCampaignByIdEndpoint(id);
  }

  createCampaign(model: CampaignRequestModel): Observable<string> {
    const formData = new FormData();
    formData.append("Title", model.title);
    formData.append("Synopsis", model.synopsis);
    formData.append("Tags", model.tags);
    formData.append("PictureFile", model.pictureFile);
    formData.append("Mode", String(model.mode.value));
    formData.append("Publication", String(model.publication.value));

    return this.httpClient.post<string>(`${this.apiUrl}/campaigns`, formData).pipe(
      tap(() => this.invalidateCampaignsCache())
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

    return this.httpClient
      .patch<string>(`${this.apiUrl}/campaigns/${campaignId}/update`, formData)
      .pipe(
        tap(() => this.invalidateCampaignsCache()),
    );
  }

  sendInvite(campaignId: string, model: NewInviteRequest): Observable<string> {
    return this.client.sendInviteForCampaignEndpoint(campaignId, model);
  }

  getSentInvites(campaignId: string, pageSize: number, currentPage: number) {
    return this.client.getSendInvitesEndpoint(campaignId, pageSize, currentPage);
  }

  resendInvite(campaignId: string, inviteId: string) {
    return this.client.resendInviteForCampaignEndpoint(campaignId, inviteId);
  }

  retractInvite(campaignId: string, inviteId: string) {
    return this.client.retractInviteForCampaignEndpoint(campaignId, inviteId);
  }

  private invalidateCampaignsCache(): void {
    this.pagedCache.clear();
    this.refresh$.next();
  }
}
