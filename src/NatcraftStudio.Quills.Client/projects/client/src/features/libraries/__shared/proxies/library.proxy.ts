import { inject, Injectable } from "@angular/core";
import { ILibraryProxy } from "../../../../core/proxies/library-proxy/library-proxy.abstract";
import { Observable } from "rxjs";
import { LibraryApiClient, LibraryRequirementsResponse, PagedLibraryResponse } from "../../../../apis/catalog/library";
import { Store } from "../../../../core/caching/store.cache";

@Injectable({providedIn: 'root'})
export class LibraryProxy implements ILibraryProxy {
    private client = inject(LibraryApiClient);

    private requirements = new Store<string, LibraryRequirementsResponse>();
    private libraries = new Store<string, PagedLibraryResponse>();

    getRequirements(id: string): Observable<LibraryRequirementsResponse> {
        return this.requirements.get(id, () => this.client.getLibraryRequirementsEndpoint(id))
    }
    
    getLibraries(campaignId: string, pageSize: number, currentPage: number): Observable<PagedLibraryResponse> {
        const key = `${campaignId}_${pageSize}_${currentPage}`;
        return this.libraries.get(key, () => this.client.getLibrariesEndpoint(campaignId, true, pageSize, true, currentPage));
    }
}