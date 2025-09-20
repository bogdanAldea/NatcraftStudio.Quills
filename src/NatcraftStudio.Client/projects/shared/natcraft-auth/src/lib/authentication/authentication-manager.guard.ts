import { inject } from "@angular/core";
import { CanActivateFn } from "@angular/router";
import { AuthenticationManagerService } from "./authentication-manager.service";
import { IDENTITY_PROXY_TOKEN, IdentityProxy } from "@shared/natcraft-auth";
import { catchError, finalize, map, of, switchMap, take } from "rxjs";

export const authenticationGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthenticationManagerService);

  const verifyLoggedInUser = () => {
    return authService.verifiedAccount.pipe(
      map(() => true),
      catchError(() => of(false))
    );
  };

  const triggerLoginAction = () => {
    return authService.signIn().pipe(
      switchMap(() => verifyLoggedInUser()),
      finalize(() => console.log("done"))
    );
  };

  return authService.isAuthenticated$.pipe(
    take(1),
    switchMap((isAuthenticated) => {
      return isAuthenticated ? verifyLoggedInUser() : triggerLoginAction();
    })
  );
};
