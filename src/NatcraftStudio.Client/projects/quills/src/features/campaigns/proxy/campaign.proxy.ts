import { inject, Injectable } from "@angular/core";
import { QuillsApiClient, PagedResultOfCampaignDto } from "@shared/natcraft-auth";
import { Observable } from "rxjs";

@Injectable({providedIn: 'root'})
export class CampaignProxy {
    private client = inject(QuillsApiClient);

    getCampaignsForPlayer(): Observable<PagedResultOfCampaignDto> {
        return this.client.getCampaignsForPlayerEndpoint(1, 1);
    }
}