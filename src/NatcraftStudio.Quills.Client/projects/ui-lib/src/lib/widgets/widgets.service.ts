import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable } from "rxjs";

@Injectable({ providedIn: 'root' })
export class WidgetServiceBus<T> {
  private channels = new Map<string, BehaviorSubject<T | undefined>>();

  select(id: string, value: T | undefined): void {
    this.subject(id).next(value);
  }

    selected$(id: string): Observable<T | undefined> {
    return this.subject(id).asObservable() as Observable<T | undefined>;
  }

  private subject(id: string): BehaviorSubject<T | undefined> {
    let s = this.channels.get(id);
    if (!s) {
      s = new BehaviorSubject<T | undefined>(undefined);
      this.channels.set(id, s);
    }
    return s;
  }
}