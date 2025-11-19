import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class SpinnerService {
  private states = new Map<string, BehaviorSubject<boolean>>();

  private subject(key: string): BehaviorSubject<boolean> {
    let s = this.states.get(key);
    if (!s) {
      s = new BehaviorSubject<boolean>(false);
      this.states.set(key, s);
    }
    return s;
  }

  visible$(id: string) {
    return this.state$(id)
  }

  state$(key: string): Observable<boolean> {
    return this.subject(key).asObservable();
  }

  show(key: string): void {
    this.subject(key).next(true);
  }

  hide(key: string): void {
    this.subject(key).next(false);
  }

  toggle(key: string): void {
    const s = this.subject(key);
    s.next(!s.value);
  }

  remove(key: string): void {
    this.states.get(key)?.complete();
    this.states.delete(key);
  }
}
