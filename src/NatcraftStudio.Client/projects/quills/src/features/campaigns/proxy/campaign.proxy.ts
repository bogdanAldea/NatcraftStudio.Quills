import { inject, Injectable } from "@angular/core";
import { QuillsApiClient, PagedResultOfCampaignDto, CampaignRequirementsResponse, CampaignCacheResponse, CampaignId } from "@shared/natcraft-auth";
import { Observable, shareReplay } from "rxjs";

@Injectable({providedIn: 'root'})
export class CampaignProxy {
    private client = inject(QuillsApiClient);
    private _campaigns$?: Observable<PagedResultOfCampaignDto>;

    getCampaignsForPlayer(): Observable<PagedResultOfCampaignDto> {
    if (!this._campaigns$) {
        this._campaigns$ = this.client
            .getCampaignsForPlayerEndpoint(1, 1)
            .pipe(
                shareReplay({ bufferSize: 1, refCount: true })
            );
    }
    
    return this._campaigns$;
    }

    getCampaignRequirements(id?: string): Observable<CampaignRequirementsResponse> {
        return this.client.getCampaignRequirements(null);
    }

    startCampaignCache(): Observable<CampaignCacheResponse> {
        return this.client.startCampaignCacheSession();
    }

    checkCampaignCache(): Observable<CampaignCacheResponse> {
        return this.client.checkCampaignCacheSessionEndpoint();
    }
}