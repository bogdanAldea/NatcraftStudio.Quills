import { inject } from "@angular/core";
import { CanActivateFn } from "@angular/router";
import { AuthenticationService } from "./authentication.service";
import { defer, filter, finalize, Observable, of, switchMap, take, tap } from "rxjs";
import { SpinnerService } from "../../../ui-lib/src/lib/components/spinners/spinner/spinner.service";

export const authenticationGuard: CanActivateFn = () => {
    const authenticationService = inject(AuthenticationService);
    const spinnerService = inject(SpinnerService);

    const triggerLoginAction = () =>
    authenticationService.signIn().pipe(
      switchMap(() => authenticationService.isAuthenticated$.pipe(filter(Boolean), take(1)))
    );

  return defer(() => {
    spinnerService.show('global');
    return authenticationService.isAuthenticated$.pipe(
      take(1),
      switchMap((isAuthenticated) => (isAuthenticated ? of(true) : triggerLoginAction())),
      finalize(() => spinnerService.hide('global'))
    );
  });
}