import { R } from "@angular/cdk/keycodes";
import { Type } from "@angular/core";
import { UrlTree } from "@angular/router";

export type NavigationalLinkResult = string | readonly string[] | UrlTree;
export type ExecutableLinkResult = void;
export type LinkResult = NavigationalLinkResult | ExecutableLinkResult;

export interface BaseLinkId {
    readonly id: string;
}

export interface BaseLinkLabel {
    readonly label: string;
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
    readonly route: string;

    constructor(
        id: string,
        icon: string,
        label: string,
        route: string) 
    {
        this.id = id;
        this.icon = icon;
        this.label = label;
        this.route = route;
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
    readonly action: () => void;

        constructor(
        id: string,
        icon: string,
        label: string,
        action: () => void) 
    {
        this.id = id;
        this.icon = icon;
        this.label = label;
        this.action = action;
    }

    toDestination(): void {
        this.action();
    }
    getType(): Type<IBaseLink<void>> {
        return ExecutableLink;
    }
}