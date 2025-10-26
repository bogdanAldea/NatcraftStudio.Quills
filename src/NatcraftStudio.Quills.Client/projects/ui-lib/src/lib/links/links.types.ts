import { R } from "@angular/cdk/keycodes";
import { Type } from "@angular/core";
import { Params, UrlTree } from "@angular/router";
import { BaseLabeledGroup } from "./links.groups";

export type NavigationalLinkResult = string | readonly string[] | UrlTree;
export type ExecutableLinkResult = void;
export type LinkResult = NavigationalLinkResult | ExecutableLinkResult;

export interface BaseLinkId {
    readonly id: string;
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
    readonly icon: string;
    readonly label: string;
    readonly description?: string;
    readonly route: string;
    readonly queryParam?: Params

    constructor(
        id: string,
        icon: string,
        label: string,
        route: string,
        queryParam?: Params,
        description?: string,) 
    {
        this.id = id;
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
}

export class ExecutableLink implements ILink<ExecutableLinkResult> {
    readonly id: string;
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