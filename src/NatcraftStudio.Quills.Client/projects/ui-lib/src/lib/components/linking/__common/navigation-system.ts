import { Injectable } from "@angular/core";
import { Group } from "../groups/types/group.type";
import { AbstractActivatableNavigationContext, AbstractNavigationContext } from "./navigation-context.abstract";

@Injectable()
export class GlobalNavigationSystemService {
    private _contexts: AbstractActivatableNavigationContext[] = [];

    clearContexts() {
        this._contexts = [];
    }

    getActiveContexts(): ReadonlyArray<AbstractActivatableNavigationContext> {
        return this._contexts.filter(context => context.isActive())
    }

    registerContext(context: AbstractActivatableNavigationContext): void {
        const hasContextTypeRegistered = this._contexts
            .some(existing => existing instanceof (context as any).constructor);
        
        if (!hasContextTypeRegistered)
            this._contexts.push(context);
    }

    getNavigationGroups(): ReadonlyArray<Group> {
        const x = this._contexts
            .filter(context => { return context.isActive() })
            .flatMap(context => { return context.getGroups() })
            .filter(group => group !== undefined)
            .sort((current, next) => current.sortId - next.sortId)

        return x;
    }
}