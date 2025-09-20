import { Injectable } from "@angular/core";
import { BehaviorSubject } from "rxjs";

@Injectable({providedIn: 'root'})
export class SpinnerService {
    private _count = 0;
    private _visible$ = new BehaviorSubject(false);
    readonly visible$ = this._visible$.asObservable();

    show(): void {
        this._count++;
        if (this._count === 1) this._visible$.next(true);
    }

    hide(): void {
        this._count = Math.max(0, this._count - 1);
        if (this._count === 0) this._visible$.next(false);
    }

    reset(): void {
        this._count = 0;
        this._visible$.next(false);
    }
}