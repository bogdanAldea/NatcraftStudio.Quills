import { Type } from "@angular/core";
import { UrlTree } from "@angular/router";

export type NavigationalLinkResult = string | readonly any[] | UrlTree | null | undefined;

export type ExecutableLinkResult = void;

export type LinkResult = NavigationalLinkResult | ExecutableLinkResult;

export interface BaseLinkData {
    readonly id: string;
    readonly label: string;
    readonly icon: string;
    readonly description?: string;
}

export interface BaseNavigationalLinkData extends BaseLinkData {
    readonly route: string;
}

export interface BaseExecutableLinkData extends BaseLinkData {
    readonly action: () => void;
}

export interface IIconLink {
    readonly icon: string;
}

export interface IBaseLink<TResult> {
    readonly id: string;
    readonly label: string;
    readonly description?: string;

    toDestination(): TResult;
    getType(): Type<IBaseLink<TResult>>;
}

export interface ILink<TResult> extends
    IBaseLink<TResult>, IIconLink {}

export class NavigationalIconLink implements ILink<NavigationalLinkResult> {
    readonly id: string;
    readonly label: string;
    readonly route: string;
    readonly icon: string;
    readonly description?: string;

    constructor(data: BaseNavigationalLinkData)
    {
        this.id = data.id;
        this.label = data.label;
        this.route = data.route;
        this.icon = data.icon;
        this.description = data.description;
    }

    getRoute(): string {
        return this.route;
    }

    toDestination(): string {
        return this.route;
    }

    getType(): Type<IBaseLink<string>> {
        return NavigationalIconLink;
    }
}

export class ExecutableLink implements ILink<ExecutableLinkResult> {
    readonly id: string;
    readonly label: string;
    readonly icon: string;
    readonly action: () => void;

    constructor(data: BaseExecutableLinkData) 
    {
        this.id = data.icon;
        this.label = data.label;
        this.icon = data.icon;
        this.action = data.action;
    }
    
    getType(): Type<IBaseLink<void>> {
        return ExecutableLink;
    }

    toDestination(): void {
        this.action();
    }  
}