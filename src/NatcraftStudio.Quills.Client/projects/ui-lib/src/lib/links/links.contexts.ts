import { Injectable } from "@angular/core";
import { BaseIdGroup, BaseSortGroup } from "./links.groups";
import { ILink, LinkResult } from "./links.types";

export interface RouteContext {
    url: string;
    params: Record<string, any>;
    data:   Record<string, any>;
    query:  Record<string, any>;
}

export abstract class BaseNavigationContext<TGroup> {
    constructor(private routeContext: RouteContext) {}

    protected getFullPath(): string {
        return this.routeContext.url;
    }

    protected getParam(key: string): string | null {
        return this.routeContext.params[key];
    }

    protected getData<T>(key: string): T | undefined {
        return this.routeContext.data[key];
    }

    abstract isActive(): boolean;
    
    abstract getLinkGroups(): TGroup[] | undefined;
}

@Injectable({providedIn: 'root'})
export class NavigationSystemService<TGroup extends BaseSortGroup> {
    private _contexts: BaseNavigationContext<TGroup>[] = [];

    clearContexts() {
        this._contexts = [];
    }

    registerContext(context: BaseNavigationContext<TGroup>): void {
        const hasContextTypeRegistered = this._contexts
            .some(existing => existing instanceof (context as any).constructor);

        if (!hasContextTypeRegistered)
            this._contexts.push(context);
    }

    getNavigationGroups(): (TGroup)[] {
        return this._contexts
            .filter(context => { return context.isActive()} )
            .flatMap(context => { return context.getLinkGroups() })
            .filter(group => group !== undefined)
            .sort((current, next) => current.sortId - next.sortId)
    }

    getActiveContexts(): BaseNavigationContext<TGroup>[] {
        return this._contexts.filter(context => context.isActive());
    }
}