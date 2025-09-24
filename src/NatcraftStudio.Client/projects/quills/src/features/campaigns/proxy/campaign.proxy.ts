import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { QuillsApiClient, PagedResultOfCampaignDto, CampaignRequirementsResponse, CampaignCacheResponse, CampaignId, CacheCampaignProfileCommand, CacheCampaignSettingsCommand } from "@shared/natcraft-auth";
import { Observable, shareReplay } from "rxjs";
import { environment } from "../../../environments/environment";

@Injectable({providedIn: 'root'})
export class CampaignProxy {
    private client = inject(QuillsApiClient);
    private httpClient = inject(HttpClient);

    private _campaigns$?: Observable<PagedResultOfCampaignDto>;
    private _campaignCacheSession$?: Observable<CampaignCacheResponse>;
    private _campaignRequirements?: Observable<CampaignRequirementsResponse>;

    getCampaignsForPlayer(refresh: boolean = false): Observable<PagedResultOfCampaignDto> {
        if (refresh || !this._campaigns$) {
             this._campaigns$ = this.client
                .getCampaignsForPlayerEndpoint(1, 1)
                .pipe(
                    shareReplay({ bufferSize: 1, refCount: true })
                );
        }

        return this._campaigns$;
    }

    getCampaignRequirements(refresh: boolean = false): Observable<CampaignRequirementsResponse> {
        if (refresh || !this._campaignRequirements) {
            this._campaignRequirements = this.client
            .getCampaignRequirements(null)
            .pipe(shareReplay({ bufferSize: 1, refCount: true }));
        }

        return this._campaignRequirements;
    }

    startCampaignCache(): Observable<CampaignCacheResponse> {
        return this.client.startCampaignCacheSession();
    }

    checkCampaignCache(refresh: boolean = false): Observable<CampaignCacheResponse> {
        if (refresh || !this._campaignCacheSession$) {
            this._campaignCacheSession$ = this.client
                .checkCampaignCacheSessionEndpoint()
                .pipe(shareReplay({ bufferSize: 1, refCount: true }));
        } 

        return this._campaignCacheSession$;
    }

    cacheCampaignProfile(request: CacheCampaignProfileCommand): Observable<CampaignCacheResponse> {
        return this.client.cacheCampaignProfileEndpoint(request);
    }

    cacheCampaignSettings(request: CacheCampaignSettingsCommand): Observable<CampaignCacheResponse> {
        return this.client.cacheCampaignSettingsEndpoint(request);
    }

    cacheCampaignPicture(request: FormData): Observable<CampaignCacheResponse> {      
        return this.httpClient.post<CampaignCacheResponse>(
         `${environment.apiUrl}/cache-picture`,
         request,
         { headers: { Accept: 'application/json'}}
      )
    }
}