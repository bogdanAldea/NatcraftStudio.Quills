import { inject, Injectable } from "@angular/core";
import { LibraryApiClient, LibraryRequirementsResponse } from "../../../apis/catalog/library";
import { LocalCache } from "@nat/utils";
import { Observable } from "rxjs";

@Injectable({providedIn: 'root'})
export class LibraryProxy {
    private client = inject(LibraryApiClient);

    private libratyRequirements = new LocalCache<string, LibraryRequirementsResponse>();
    
    getLibraryRequirements(id: string): Observable<LibraryRequirementsResponse> {
        return this.libratyRequirements.get(id, () => this.client.getLibraryRequirementsEndpoint(id));
    }
}