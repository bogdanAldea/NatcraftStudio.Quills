import { inject, Injectable, Signal, signal } from "@angular/core";
import { ActivatedRoute, ActivatedRouteSnapshot, Data, Router } from "@angular/router";
import { RouteContext } from "./routing.types";

@Injectable()
export class RoutingContextService {
    private _router: Router = inject(Router);
    private _route: ActivatedRoute = inject(ActivatedRoute);
    private _paramStore: RouteParamStore = inject(RouteParamStore);
    private _dataStore: RouteDataStore = inject(RouteDataStore);
    private _params: Record<string, any>;

    constructor() {
        this.deepestRoute();
        this._params = this.collectParams();
        this.setParamsToStore(this._params);
        this.setDataToStore();
    }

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
        return this._paramStore;
    }

    setParamsToStore(params: Record<string, any>): void {
        this._paramStore.campaignId.set(params['campaignId'] ?? null);
        this._paramStore.characterId.set(params['characterId'] ?? null);
        this._paramStore.factionId.set(params['factionId'] ?? null);
        this._paramStore.artefactId.set(params['artefactId'] ?? null);
        this._paramStore.libraryId.set(params['libraryId'] ?? null);
    }

    setDataToStore(route: ActivatedRoute = this._route, router: Router = this._router): void {
        this._dataStore.data.set(route.snapshot.data);
        this._dataStore.url.set(router.url);
    }

    getRouteContext(
        params: Record<string, any> = this._params,
        route: ActivatedRoute = this._route, 
        router: Router = this._router): RouteContext {
        return {
            route: route,
            url: router.url,
            data: route.snapshot.data,
            params: params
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

    toRecord(): Record<string, string | null> {
        return {
            'campaignId': this.campaignId(),
            'characterId': this.characterId(),
            'factionId': this.factionId(),
            'artefactId': this.artefactId()
        }
    }
}

@Injectable({providedIn: 'root'}) 
export class RouteDataStore {
    url = signal<string | null>(null);
    data = signal<Data | null>(null);
}