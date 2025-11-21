import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class SpinnerService {
  private counts = new Map<string, number>();
  private states = new Map<string, BehaviorSubject<boolean>>();

  private subject(key: string): BehaviorSubject<boolean> {
    let s = this.states.get(key);
    if (!s) {
      s = new BehaviorSubject<boolean>(false);
      this.states.set(key, s);
    }
    return s;
  }

  visible$(key: string): Observable<boolean> {
    return this.subject(key).asObservable();
  }

  show(key: string): void {
    const current = this.counts.get(key) ?? 0;
    const next = current + 1;
    this.counts.set(key, next);

    // If this is the first active request -> show spinner
    if (next === 1) {
      this.subject(key).next(true);
    }
  }

  hide(key: string): void {
    const current = this.counts.get(key) ?? 0;
    const next = Math.max(0, current - 1);
    this.counts.set(key, next);

    if (next === 0) {
      this.subject(key).next(false);
    }
  }

  remove(key: string): void {
    this.counts.delete(key);
    this.states.get(key)?.complete();
    this.states.delete(key);
  }
}
