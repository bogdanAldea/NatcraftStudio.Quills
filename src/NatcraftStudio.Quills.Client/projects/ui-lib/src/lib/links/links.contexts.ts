import { Injectable } from "@angular/core";
import { Group } from "./links.groups";
import { BaseLinkContext, BaseLinkOptions, NavLinkContext, NavLinkOptions } from "./links.types";
import { RouteContext } from '@nat/utils';

export interface MemberRole {
    campaignId: string;
    role: number
}

export abstract class BaseNavigationContext {
    protected path: string = "";
    protected groups: Group[];
    protected set: string;
    protected context: RouteContext;
    protected roles: MemberRole[];
    protected filters: any[] = [];

    constructor(
        groups: Group[],
        set: string,
        context: RouteContext,
        roles: MemberRole[]
    ) {
        this.groups = groups;
        this.set = set;
        this.context = context;
        this.roles = roles;
        this.setAbsolutePath()
    }

    abstract setAbsolutePath(): void;

    abstract isActive(): boolean;

    abstract setFilters(): any;

    protected getFullPath(): string {
        return this.context.url;
    }

    protected getParam(key: string): string | null {
        return this.context.params[key];
    }

    protected getData<T>(key: string): T | undefined {
        return this.context.data[key];
    }

    protected transformLinks(links: BaseLinkContext<BaseLinkOptions>[]) {
        return links
            .filter(link => link.kind === 'nav-link' && !link.link.isScoped)
            .map(link => {
                var navLink = link as BaseLinkContext<NavLinkOptions>
                return new NavLinkContext(navLink.link, navLink.kind, {route: `${this.path}/${navLink.options.route}`})
            })
    }
    
    getLinksFromGroups(): Group[] {
        this.setFilters();

        return this.groups
        .filter(group => group.groupSet === this.set)
        .filter(group => this.filters.every(predicate => predicate(group)))
        .map(x => new Group(
            x.id,
            x.groupSet, 
            x.label,
            x.sortId,
            this.transformLinks(x.links),
            x.permissions
        ))
    }

    protected getLinks(links: BaseLinkContext<BaseLinkOptions>[]): BaseLinkContext<BaseLinkOptions>[] {
        return this.transformLinks(links);
    }
}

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

    getNavigationGroups(): Group[] {
        return this._contexts
            .filter(context => { return context.isActive()} )
            .flatMap(context => { return context.getLinksFromGroups()})
            .filter(group => group !== undefined)
            .sort((current, next) => current.sortId - next.sortId)
    }

    getActiveContexts(): BaseNavigationContext[] {
        return this._contexts.filter(context => context.isActive());
    }
}