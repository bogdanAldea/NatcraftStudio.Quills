import { RouteContext, UserViewModel } from "@nat/utils";
import { Group } from "../groups/types/group.type";
import { LinkTransformer } from "./transformer.helper";

export abstract class AbstractNavigationContext {
    protected _groups: ReadonlyArray<Group>;
    protected _groupSet: Readonly<string>;
    protected _absolutePath: string = ""; 
    protected _routeContext: Readonly<RouteContext>;
    protected _user: Readonly<UserViewModel>;
    protected _transformer: Readonly<LinkTransformer>;
    protected readonly filters: any[] = [];

    constructor(
        groups: ReadonlyArray<Group>,
        groupSet: string,
        routeContext: RouteContext,
        user: Readonly<UserViewModel>,
    ) {
        this._groups = groups;
        this._groupSet = groupSet;
        this._routeContext = routeContext;
        this._user = user;

        this.setAbsolutePath();
        this.setFilters();

        this._transformer = new LinkTransformer(this._absolutePath);

        this.filters.forEach(filter => this._transformer.setFilter(filter))
    }

    protected abstract setAbsolutePath(): void;

    protected abstract setFilters(): void;

    public getGroups() {
        return this._transformer.fromGroups(this._groups);
    }
}

export abstract class AbstractActivatableNavigationContext extends AbstractNavigationContext {
    abstract isActive(): boolean;
}