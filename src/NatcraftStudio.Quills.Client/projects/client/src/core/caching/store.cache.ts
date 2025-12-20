import { Observable, shareReplay, startWith, Subject, switchMap } from "rxjs";

export class Store<TKey, TValue> {
    private refresh$ = new Subject<void>();
    private data = new Map<TKey, Observable<TValue>>;

    get(key: TKey, delegate: () => Observable<TValue>) {
        const cached$ = this.data.get(key);

        if (cached$) return cached$;

        const stream$ = this.refresh$.pipe(
            startWith(void 0),
            switchMap(() => delegate()),
            shareReplay(1)
        );

        this.data.set(key, stream$);
        return stream$;
    }

    invalidate(): void {
        this.data.clear();
        this.refresh$.next();
    }
}