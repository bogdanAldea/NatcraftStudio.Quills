import { inject, Inject, Injectable } from "@angular/core";
import { MatSnackBar } from "@angular/material/snack-bar";

@Injectable({providedIn: 'root'})
export class SnackbarService {
    private _snackbar = inject(MatSnackBar);

    notify(text: string, error: boolean = false) {
        this._snackbar.open(text, undefined, {
            horizontalPosition: 'right',
            verticalPosition: 'top',
            panelClass: error === true ? 'notification-error' : 'notification-success',
            politeness: 'assertive',
            duration: 3500
        })
    }
}