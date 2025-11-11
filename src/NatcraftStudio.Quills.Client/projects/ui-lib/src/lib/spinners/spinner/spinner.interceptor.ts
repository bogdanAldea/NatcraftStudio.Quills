import { HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { SpinnerService } from "./spinner.service";
import { finalize } from "rxjs";

export const spinnerInterceptor: HttpInterceptorFn = (req, next) => {
    const service = inject(SpinnerService);

    service.show("global");
    return next(req).pipe(finalize(() => service.hide('global')));
}