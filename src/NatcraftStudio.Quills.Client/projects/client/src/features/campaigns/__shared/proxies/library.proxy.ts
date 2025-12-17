import { Observable } from "rxjs";
import { LIBRARY_API_BASE_URL, LibraryApiClient, PagedLibraryResponse } from "../../../../apis/catalog/library";
import { ICampaignLibraryProxy } from "../../../../core/proxies/library-proxy/library-proxy.abstract";
import { inject } from "@angular/core";
import { Store } from "../../../../core/caching/store.cache";

export class CampaignLibraryProxy implements ICampaignLibraryProxy {
    private readonly client = inject(LibraryApiClient);

    private readonly dropdownLibraries = new Store<string, PagedLibraryResponse>();

    getLibraries(campaignId: string, pageSize: number = 0, currentPage: number = 0): Observable<PagedLibraryResponse> {
        const key = `${campaignId}_${pageSize}_${currentPage}`;
        return this.dropdownLibraries.get(key, () => this.client.getLibrariesEndpoint(campaignId, false, 1000, false, 1));
    }
}