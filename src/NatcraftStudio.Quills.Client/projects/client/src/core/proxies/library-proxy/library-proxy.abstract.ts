import { Observable } from "rxjs";
import { LibraryRequirementsResponse } from "../../../apis/catalog/library";

export interface ILibraryProxy {
    getRequirements(id: string): Observable<LibraryRequirementsResponse>;
}