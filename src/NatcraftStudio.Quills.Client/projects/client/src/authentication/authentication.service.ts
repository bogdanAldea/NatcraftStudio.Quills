import { inject, Injectable } from "@angular/core";
import { AuthService, User } from "@auth0/auth0-angular";
import { BehaviorSubject, Observable, of, switchMap } from "rxjs";
import { AccountApiClient } from "../apis/system/accounts";

@Injectable({ providedIn: 'root' })
export class AuthenticationService {
  private auth0 = inject(AuthService);
  private accountClient = inject(AccountApiClient);

  private readonly _hasFirstLogin = new BehaviorSubject<boolean | null>(null);
  readonly hasFirstLogin$ = this._hasFirstLogin.asObservable();

  constructor() {
    this.auth0.isAuthenticated$
      .pipe(
        switchMap(isAuth =>
          isAuth
            ? this.accountClient.checkAccountFirstLoginEndpoint()
            : of(null)
        )
      )
      .subscribe(value => this._hasFirstLogin.next(value));
  }

  get isAuthenticated$(): Observable<boolean> {
    return this.auth0.isAuthenticated$;
  }

  get user$(): Observable<User | null | undefined> {
    return this.auth0.user$;
  }

  signIn(): Observable<void> {
    return this.auth0.loginWithRedirect();
  }

  signout(): Observable<void> {
    return this.auth0.logout({
      logoutParams: { returnTo: window.location.origin }
    });
  }
}
