import { Type } from "@angular/core";
import { Params, UrlTree } from "@angular/router";

export type NavigationalLinkResult = string | readonly string[] | UrlTree;
export type ExecutableLinkResult = void;
export type LinkResult = NavigationalLinkResult | ExecutableLinkResult;

export interface BaseLinkId {
    readonly id: string;
    readonly isScoped: boolean;
}

export interface BaseLinkLabel {
    readonly label: string;
    readonly description?: string
}

export interface BaseLinkIcon {
    readonly icon: string;
}

export interface IconLink extends BaseLinkId, BaseLinkIcon {}

export interface LabelLink extends BaseLinkId, BaseLinkLabel {}

export interface Link extends BaseLinkId, BaseLinkIcon, BaseLinkLabel {}

export interface IBaseLink<TResult> {
    toDestination(): TResult;
    getType(): Type<IBaseLink<TResult>>;
}

export interface ILabelLink<TResult> extends LabelLink, IBaseLink<TResult>{}

export interface IIconLink<TResult> extends IconLink, IBaseLink<TResult>{}

export interface ILink<TResult> extends Link, IBaseLink<TResult>{}

export class NavigationalLink implements ILink<NavigationalLinkResult> {
    readonly id: string;
    readonly isScoped: boolean;
    readonly icon: string;
    readonly label: string;
    readonly description?: string;
    readonly route: string;
    readonly queryParam?: Params

    constructor(
        id: string,
        isScoped: boolean,
        icon: string,
        label: string,
        route: string,
        queryParam?: Params,
        description?: string,) 
    {
        this.id = id;
        this.isScoped = isScoped
        this.icon = icon;
        this.label = label;
        this.route = route;
        this.queryParam = queryParam
        this.description = description
    }

    toDestination(): NavigationalLinkResult {
        return this.route;
    }
    getType(): Type<IBaseLink<NavigationalLinkResult>> {
        return NavigationalLink;
    }

    static createScoped(
        id: string,
        icon: string,
        label: string,
        route: string,
        queryParam?: Params,
        description?: string,
    ): ILink<NavigationalLinkResult> {
        return new NavigationalLink(
            id,
            true,
            icon,
            label,
            route,
            queryParam,
            description
        );
    }

    static createNotScoped(
        id: string,
        icon: string,
        label: string,
        route: string,
        queryParam?: Params,
        description?: string,
    ): ILink<NavigationalLinkResult> {
        return new NavigationalLink(
            id,
            false,
            icon,
            label,
            route,
            queryParam,
            description
        );
    }
}

export class ExecutableLink implements ILink<ExecutableLinkResult> {
    readonly id: string;
    readonly isScoped: boolean;
    readonly icon: string;
    readonly label: string;
    readonly description?: string;
    readonly action: () => void;

        constructor(
        id: string,
        icon: string,
        label: string,
        action: () => void,
        description?: string) 
    {
        this.id = id;
        this.isScoped = false;
        this.icon = icon;
        this.label = label;
        this.description = description;
        this.action = action;
    }

    toDestination(): void {
        this.action();
    }
    getType(): Type<IBaseLink<void>> {
        return ExecutableLink;
    }
}