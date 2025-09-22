import { ActivatedRoute } from "@angular/router";
import { LinkGroup } from "./links.group.types";
import { ILink, LinkResult } from "./links.link.types";

export interface RouteContext {
    url: string;
    params: Record<string, any>;
    route: ActivatedRoute;
    query:  Record<string, any>;
}

export abstract class BaseNavigationContext {
    constructor(private routeContext: RouteContext) {}

    protected getFullPath(): string {
        return this.routeContext.url;
    }

    protected getParam(key: string): string | null {
        return this.routeContext.params[key];
    }

    protected getData<T>(key: string): T | undefined {
        return this.routeContext.route.snapshot.data[key];
    }

    abstract isActive(): boolean;
    abstract getLinkGroups(): LinkGroup<ILink<LinkResult>>[] | undefined;
}