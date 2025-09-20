import { inject, Injectable, InjectionToken } from "@angular/core";
import { Observable } from "rxjs";
import { IdentityApiClient, AccountResponse } from ".";

export const IDENTITY_PROXY_NAME = "IdentityProxy"

export const IDENTITY_PROXY_TOKEN = new InjectionToken<IIdentityProxy>(IDENTITY_PROXY_NAME);

export interface IIdentityProxy {
    verifyLoggedInUser(): Observable<AccountResponse>;
}

@Injectable({providedIn: 'root'})
export class IdentityProxy  {
    private _identityApiClient = inject(IdentityApiClient);

    verifyLoggedInUser(): Observable<AccountResponse> {
        return this._identityApiClient.verifyLoggedInUserEndpoint()
    }

}