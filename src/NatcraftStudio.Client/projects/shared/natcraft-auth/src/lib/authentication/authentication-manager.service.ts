import { inject, Injectable } from "@angular/core";
import { AuthService } from "@auth0/auth0-angular";
import { IdentityProxy, AccountResponse } from "@shared/natcraft-auth";
import { defer, Observable, of, shareReplay, tap } from "rxjs";

@Injectable({providedIn: "root"})
export class AuthenticationManagerService {
    private service = inject(AuthService);
    private identityProxy = inject(IdentityProxy);

    private cachedAccount?: AccountResponse | null;
    private _verifiedAccount$?: Observable<AccountResponse>;

    get isAuthenticated$(): Observable<boolean> {
        return this.service.isAuthenticated$;
    }

    get verifiedAccount(): Observable<AccountResponse> {
        if (!this._verifiedAccount$) {
        this._verifiedAccount$ = defer(() =>
            this.cachedAccount
            ? of(this.cachedAccount)
            : this.identityProxy.verifyLoggedInUser()
        ).pipe(
            tap(acc => (this.cachedAccount = acc)),
            shareReplay({ bufferSize: 1, refCount: true })
        );
        }
        return this._verifiedAccount$;
    }

    signIn(): Observable<void> { 
        return this.service.loginWithRedirect(); 
    }

    signOut(): void {
        this.service.logout({
            logoutParams: { returnTo: window.location.origin}
        })
    }
}