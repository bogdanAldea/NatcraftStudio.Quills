import { HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { AuthService } from "@auth0/auth0-angular";
import { exhaustMap, from } from "rxjs";

export const authenticationInterceptor : HttpInterceptorFn = (request, next) => {
    const auth0 = inject(AuthService);

    return from(auth0.getAccessTokenSilently())
        .pipe(
            exhaustMap(token => {
                const modifiedReq = request.clone({
                withCredentials: true,
                setHeaders: token ? { Authorization: `Bearer ${token}` } : {},
            });

            return next(modifiedReq)
            })
        )
}