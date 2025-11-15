import { Subject, Observable, startWith, switchMap, shareReplay } from "rxjs";

export class LocalCache<TKey, TValue> {
  private refresh$ = new Subject<void>();
  private store = new Map<TKey, Observable<TValue>>;

  get(key: TKey, delegate: () => Observable<TValue>) {
    const cached$ = this.store.get(key);

    if (cached$) return cached$;

    const stream$ = this.refresh$.pipe(
      startWith(void 0),
      switchMap(() => delegate()),
      shareReplay({ bufferSize: 1, refCount: true })
    );

    this.store.set(key, stream$);
    return stream$;
  }

  invalidate(): void {
    this.store.clear();
    this.refresh$.next();
  }
}