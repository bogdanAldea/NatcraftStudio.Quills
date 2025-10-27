import { Injectable } from "@angular/core";
import { BehaviorSubject } from "rxjs";

@Injectable({providedIn: "root"})
export class SpinnerService {
    private shouldShow = new BehaviorSubject<boolean>(false);
    public shouldShow$ = this.shouldShow.asObservable()

    show() {
        this.shouldShow.next(true)
    }

    hide() {
        this.shouldShow.next(false)
    }
}