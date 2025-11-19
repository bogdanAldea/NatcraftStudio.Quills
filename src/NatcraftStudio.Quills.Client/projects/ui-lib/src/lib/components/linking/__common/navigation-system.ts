import { Group } from "../groups/types/group.type";
import { AbstractActivatableNavigationContext, AbstractNavigationContext } from "./navigation-context.abstract";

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
        return this._contexts
            .filter(context => context.isActive())
            .flatMap(context => context.getGroups())
            .filter(group => group !== undefined)
            .sort((current, next) => current.sortId - next.sortId)
    }
}