import { RouteContext, UserViewModel } from "@nat/utils";
import { Group } from "../groups/types/group.type";
import { LinkTransformer } from "./transformer.helper";
import { Link } from "../types/abstract-link/abstract-link.models";

type GroupFilter = (group: Group) => boolean;
type LinkFilter = (link: Link) => boolean;

export abstract class AbstractNavigationContext {
    protected _groups: ReadonlyArray<Group>;
    protected _groupSet: Readonly<string>;
    protected _absolutePath: string = ""; 
    protected _routeContext: Readonly<RouteContext>;
    protected _user: Readonly<UserViewModel>;
    protected _transformer: Readonly<LinkTransformer>;
    protected readonly groupFilters: any[] = [];
    protected readonly linkFilters: any[] = [];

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
        this.setGroupFilters();
        this.setLinkFilters();

        this._transformer = new LinkTransformer(this._absolutePath);

        this.groupFilters.forEach(filter => this._transformer.setFilter(filter));
        this.linkFilters.forEach(filter => this._transformer.setLinkFilter(filter));
    }

    protected abstract setAbsolutePath(): void;

    protected abstract setGroupFilters(): void;

    protected abstract setLinkFilters(): void

    public getGroups() {
        return this._transformer.fromGroups(this._groups)
            .filter(group => group.groupSet == this._groupSet)
    }
}

export abstract class AbstractActivatableNavigationContext extends AbstractNavigationContext {
    abstract isActive(): boolean;
}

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
    protected _user: Readonly<UserViewModel>;
    protected _transformer: Readonly<LinkTransformer> | undefined;

    constructor(
        routeContext: RouteContext,
        user: Readonly<UserViewModel>,
        groups: ReadonlyArray<Group>,
        groupSet: string,
    ) {
        this._routeContext = routeContext;
        this._user = user;
        this._groupSet = groupSet;
        this._groups = groups;
    }

    protected abstract setAbsolutePath(): void;

    protected initBase(): void {
        this.setAbsolutePath();
        this._transformer = new LinkTransformer(this._absolutePath);
    }
}

export abstract class BaseGroupFilterNavigationContext extends BaseNavigationContext implements IGroupFilter, IInitiate {
    protected readonly groupFilters: GroupFilter[] = [];

    constructor(
        routeContext: RouteContext,
        user: Readonly<UserViewModel>,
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

// export abstract class BaseLinkFilterNavigationContext extends BaseNavigationContext implements ILinkFilter, IInitiate {
//     protected readonly linkFilters: LinkFilter[] = [];

//     constructor(
//         routeContext: RouteContext,
//         user: Readonly<UserViewModel>,
//     ) {
//         super(routeContext, user)
//         this.initialize();
//     }

//     abstract setLinkFilters(): void

//     initialize(): void {
//         this.initBase();
//         this.setLinkFilters();
//         this.linkFilters.forEach(filter => this._transformer!.setLinkFilter(filter));
//     }
// }

// export abstract class BaseFilterNavigationContext extends BaseNavigationContext implements IGroupFilter, ILinkFilter, IInitiate {
//     protected readonly linkFilters: LinkFilter[] = [];
//     protected readonly groupFilters: GroupFilter[] = [];
//     protected _groups: ReadonlyArray<Group>;
//     protected _groupSet: Readonly<string>;

//     constructor(
//         routeContext: RouteContext,
//         user: Readonly<UserViewModel>,
//         groups: ReadonlyArray<Group>,
//         groupSet: string
//     ) {
//         super(routeContext, user)

//         this._groupSet = groupSet;
//         this._groups = groups;

//         this.initialize();
//     }

//     abstract setGroupFilters(): void
//     abstract setLinkFilters(): void

//     initialize(): void {
//         this.initBase();
        
//         this.setGroupFilters();
//         this.groupFilters.forEach(filter => this._transformer!.setFilter(filter));

//         this.setLinkFilters();
//         this.linkFilters.forEach(filter => this._transformer!.setLinkFilter(filter));
//     }
// }