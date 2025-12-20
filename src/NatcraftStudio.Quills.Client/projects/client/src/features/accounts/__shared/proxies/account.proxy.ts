import { inject, Injectable } from "@angular/core";
import { IAccountProxy } from "../../../../core/proxies/account-proxy/account-proxy.abstract";
import { Observable } from "rxjs";
import { AccountApiClient, AccountResponse } from "../../../../apis/system/accounts";
import { Store } from "../../../../core/caching/store.cache";

@Injectable({providedIn: 'root'})
export class AccountProxy implements IAccountProxy {
    private readonly client = inject(AccountApiClient);

    private allAccounts = new Store<string, ReadonlyArray<AccountResponse>>();
    private userAccount = new Store<string, Readonly<AccountResponse>>();
    
    getAccountsByIdentityIds(ids: ReadonlyArray<string>): Observable<ReadonlyArray<AccountResponse>> {
        const key = "ACCOUNTS_BY_IDENTITY_IDS";
        return this.allAccounts.get(key, () => this.client.getAccountsByIdentityIdsEndpoint(ids as []))
    }

    getAccountForUser(): Observable<Readonly<AccountResponse>> {
        const key = "USER_ACCOUNT";
        return this.userAccount.get(key, () => this.client.getAccountEndpoint());
    }
}