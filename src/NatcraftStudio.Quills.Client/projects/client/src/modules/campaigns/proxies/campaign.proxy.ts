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
  
  private camapaignCache = new LocalCache<string, CampaignResponse>();
  private pagedCache = new LocalCache<string, PagedCampaignResponse>();
  private requirementsCache = new LocalCache<string, CampaignRequirementResponse>();
  private inviteRequirementsCache = new LocalCache<string, InviteRequirementResponse>();

  getCampaignRequirements(id: string): Observable<CampaignRequirementResponse> {
    return this.requirementsCache.get(id, () => this.client.getCampaignRequirementsEndpoint(id))
  }

  getInviteRequirements(campaignId: string): Observable<InviteRequirementResponse> {
    return this.inviteRequirementsCache.get(campaignId, () => this.client.getInviteRequirementsEndpoint(campaignId))
  }

  getCampaigns(pageSize: number, currentPage: number): Observable<PagedCampaignResponse> {
    const key = `${pageSize}_${currentPage}`;
    return this.pagedCache.get(key, () => this.client.getCampaignsEndpoint(pageSize, currentPage))
  }

  getCampaignById(id: string): Observable<CampaignResponse> {
    return this.camapaignCache.get(id, () => this.client.getCampaignByIdEndpoint(id))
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

    return this.httpClient
      .patch<string>(`${this.apiUrl}/campaigns/${campaignId}/update`, formData)
      .pipe(
        tap(() => this.pagedCache.invalidate()),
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
    this.pagedCache.invalidate()
  }
}


export class LocalCache<TKey, TValue> {
  private refresh$ = new Subject<void>();
  private store = new Map<TKey, Observable<TValue>>;

  get(key: TKey, delegate: () => Observable<TValue>) {
    const cached$ = this.store.get(key);

    if (cached$) return cached$;

    const stream$ = this.refresh$.pipe(
      startWith(void 0),
      switchMap(() => delegate()),
      shareReplay({ bufferSize: 1, refCount: true })
    );

    this.store.set(key, stream$);
    return stream$;
  }

  invalidate(): void {
    this.store.clear();
    this.refresh$.next();
  }
}