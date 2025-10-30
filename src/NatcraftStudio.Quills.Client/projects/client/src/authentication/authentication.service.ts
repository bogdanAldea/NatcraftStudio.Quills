import { inject, Injectable } from "@angular/core";
import { AuthService, User } from "@auth0/auth0-angular";
import { Observable } from "rxjs";

@Injectable({providedIn: 'root'})
export class AuthenticationService {
    private auth0 = inject(AuthService);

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
        })
    }
}