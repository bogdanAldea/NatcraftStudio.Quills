import { inject, Injectable, signal } from "@angular/core";
import { ActivatedRoute, ActivatedRouteSnapshot, Data, Router } from "@angular/router";
import { RouteContext } from "./routing.types";

@Injectable({providedIn: 'root'})
export class RoutingContextService {
    private _router: Router = inject(Router);
    private _route: ActivatedRoute = inject(ActivatedRoute);
    private _store: RouteParamStore = inject(RouteParamStore);

    deepestRoute(route: ActivatedRoute = this._route): ActivatedRoute {
        let current = route;
        while (current.firstChild) current = current.firstChild;
        return current;
    }

    collectParams(snapshot: ActivatedRouteSnapshot = this._route.snapshot): Record<string, any> {
        const allParams: Record<string, any> = {};

        let current: ActivatedRouteSnapshot | null = snapshot;
        while (current) {
        Object.assign(allParams, current.params);
        current = current.firstChild!;
        }

        return allParams;
    }

    getParamStore(): RouteParamStore {
        return this._store;
    }

    setParamsToStore(params: Record<string, any>): void {
        this._store.campaignId.set(params['campaignId'] ?? null);
        this._store.characterId.set(params['characterId'] ?? null);
        this._store.factionId.set(params['factionId'] ?? null);
        this._store.artefactId.set(params['artefactId'] ?? null);
        this._store.libraryId.set(params['libraryId'] ?? null);
    }

    getRouteContext(
        params: Record<string, any>, 
        route: ActivatedRoute = this._route, 
        router: Router = this._router): RouteContext {
        return {
            url: router.url,
            data: route.snapshot.data,
            params: params,
            query: params
        }
    }
}

@Injectable({providedIn: 'root'})
export class RouteParamStore {
    campaignId = signal<string | null>(null);
    characterId = signal<string | null>(null);
    factionId = signal<string | null>(null);
    artefactId = signal<string | null>(null);
    libraryId = signal<string | null>(null);
}