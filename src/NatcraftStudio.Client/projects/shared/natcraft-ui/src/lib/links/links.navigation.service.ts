import { Injectable } from "@angular/core";
import { LinkGroup } from "./links.group.types";
import { BaseNavigationContext } from "./links.navigation.context";
import { ILink, LinkResult } from "./links.link.types";

@Injectable({providedIn: 'root'})
export class NavigationSystemService {
    private _contexts: BaseNavigationContext[] = [];

    clearContexts() {
        this._contexts = [];
    }

    registerContext(context: BaseNavigationContext): void {
        const hasContextTypeRegistered = this._contexts
            .some(existing => existing instanceof (context as any).constructor);

        if (!hasContextTypeRegistered)
            this._contexts.push(context);
    }

    getNavigationGroups(): (LinkGroup<ILink<LinkResult>>)[] {
        return this._contexts
            .filter(context => { return context.isActive()} )
            .flatMap(context => { return context.getLinkGroups() })
            .filter(group => group !== undefined)
            .sort((current, next) => current.sortId - next.sortId)
    }

    getActiveContexts(): BaseNavigationContext[] {
        return this._contexts.filter(context => context.isActive());
    }
}