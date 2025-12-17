import { Observable } from "rxjs";
import { LibraryRequirementsResponse, PagedLibraryResponse } from "../../../apis/catalog/library";

export interface ILibraryProxy {
    getRequirements(id: string): Observable<LibraryRequirementsResponse>;
    getLibraries(campaignId: string, pageSize: number, currentPage: number): Observable<PagedLibraryResponse>;
}

export interface ICampaignLibraryProxy {
    getLibraries(campaignId: string, pageSize: number, currentPage: number): Observable<PagedLibraryResponse>;
}