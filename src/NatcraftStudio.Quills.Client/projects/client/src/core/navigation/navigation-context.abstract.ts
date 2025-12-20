import { Group, Link, LinkTransformer } from "@nat/ui";
import { UserContextModel } from "../auth/facades/user.facade.model";
import { RouteContext } from "@nat/utils";

type GroupFilter = (group: Group) => boolean;
type LinkFilter = (link: Link) => boolean;

export interface IGroupFilter {
    setGroupFilters(): void;
}

export interface ILinkFilter {
    setLinkFilters(): void;
}

export interface IActivatable {
    setAbsolutePath(): void;
}

export interface IInitiate {
    initialize(): void;
}

export abstract class BaseNavigationContext {
    protected _absolutePath: string = ""; 
    protected _groups: ReadonlyArray<Group>;
    protected _groupSet: Readonly<string>;
    protected _routeContext: Readonly<RouteContext>;
    protected _user: Readonly<UserContextModel>;
    protected _transformer: Readonly<LinkTransformer> | undefined;

    constructor(
        routeContext: RouteContext,
        user: Readonly<UserContextModel>,
        groups: ReadonlyArray<Group>,
        groupSet: string,
    ) {
        this._routeContext = routeContext;
        this._user = user;
        this._groupSet = groupSet;
        this._groups = groups;
    }

    protected abstract setAbsolutePath(): void;

    public initBase(): void {
        this.setAbsolutePath();
        this._transformer = new LinkTransformer(this._absolutePath);
    }

    public getGroups() {
        return this._transformer!.fromGroups(this._groups)
            .filter(group => group.groupSet == this._groupSet)
    }
}

export abstract class BaseGroupFilterNavigationContext extends BaseNavigationContext implements IGroupFilter, IInitiate {
    protected readonly groupFilters: GroupFilter[] = [];

    constructor(
        routeContext: RouteContext,
        user: Readonly<UserContextModel>,
        groups: ReadonlyArray<Group>,
        groupSet: string,
    ) {
        super(routeContext, user, groups, groupSet)

        this.initialize();
    }

    abstract setGroupFilters(): void

    initialize(): void {
        this.initBase();  
        this.setGroupFilters();
        this.groupFilters.forEach(filter => this._transformer!.setFilter(filter));
    }
}

export abstract class BaseLinkFilterNavigationContext extends BaseNavigationContext implements ILinkFilter, IInitiate {
    protected readonly linkFilters: LinkFilter[] = [];

    constructor(
        routeContext: RouteContext,
        user: Readonly<UserContextModel>,
        groups: ReadonlyArray<Group>,
        groupSet: string,
    ) {
        super(routeContext, user, groups, groupSet)
        this.initialize();
    }

    abstract setLinkFilters(): void

    initialize(): void {
        this.initBase();
        this.setLinkFilters();
        this.linkFilters.forEach(filter => this._transformer!.setLinkFilter(filter));
    }
}

export abstract class BaseFilterNavigationContext extends BaseNavigationContext implements IGroupFilter, ILinkFilter, IInitiate {
    protected readonly linkFilters: LinkFilter[] = [];
    protected readonly groupFilters: GroupFilter[] = [];

    constructor(
        routeContext: RouteContext,
        user: Readonly<UserContextModel>,
        groups: ReadonlyArray<Group>,
        groupSet: string
    ) {
        super(routeContext, user, groups, groupSet)

        this.initialize();
    }

    abstract setGroupFilters(): void
    abstract setLinkFilters(): void

    initialize(): void {
        this.initBase();
        
        this.setGroupFilters();
        this.groupFilters.forEach(filter => this._transformer!.setFilter(filter));

        this.setLinkFilters();
        this.linkFilters.forEach(filter => this._transformer!.setLinkFilter(filter));
    }
}