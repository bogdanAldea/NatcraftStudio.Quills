import { inject, Injectable } from "@angular/core";
import { ILibraryProxy } from "../../../../core/proxies/library-proxy/library-proxy.abstract";
import { Observable } from "rxjs";
import { LibraryApiClient, LibraryRequirementsResponse } from "../../../../apis/catalog/library";
import { Store } from "../../../../core/caching/store.cache";

@Injectable({providedIn: 'root'})
export class LibraryProxy implements ILibraryProxy {
    private client = inject(LibraryApiClient);

    private requirements = new Store<string, LibraryRequirementsResponse>();

    getRequirements(id: string): Observable<LibraryRequirementsResponse> {
        return this.requirements.get(id, () => this.client.getLibraryRequirementsEndpoint(id))
    }
}