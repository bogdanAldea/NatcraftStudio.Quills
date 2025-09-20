import { HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { SpinnerService } from "./spinners.service";
import { delay, finalize } from "rxjs";

export const spinnerInterceptor: HttpInterceptorFn = (req, next) => {
    const spinner = inject(SpinnerService);

    spinner.show();
    
    return next(req).pipe(
        delay(3000),
        finalize(() => spinner.hide())
    );
};