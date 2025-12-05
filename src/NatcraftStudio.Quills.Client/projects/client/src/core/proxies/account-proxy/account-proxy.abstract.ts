import { Observable } from "rxjs";
import { AccountResponse } from "../../../apis/system/accounts";

export interface IAccountProxy {
    getAccountsByIdentityIds(ids: ReadonlyArray<string>): Observable<ReadonlyArray<AccountResponse>>;
    getAccountForUser(): Observable<Readonly<AccountResponse>>;
}