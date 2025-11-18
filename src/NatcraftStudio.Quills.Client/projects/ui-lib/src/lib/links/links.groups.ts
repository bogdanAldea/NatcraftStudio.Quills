import { BaseLinkContext, BaseLinkOptions, Link } from "./links.types";

export interface BaseIdGroup {
    readonly id: string;
    readonly links: BaseLinkContext<BaseLinkOptions>[];
    readonly groupSet: string;
}

export interface BaseSortGroup {
    readonly sortId: number;
}

export interface BaseLabeledGroup {
    readonly label: string;
}

export interface PermissionGroup {
    permissions: any[];
}

export interface IGroup extends BaseIdGroup, BaseLabeledGroup, BaseSortGroup, PermissionGroup {}

export class Group implements IGroup {
    readonly permissions: any[] = [];
    readonly id: string;
    readonly groupSet: string;
    readonly label: string;
    readonly sortId: number;
    readonly links: BaseLinkContext<BaseLinkOptions>[];

    constructor(
        id: string, 
        groupSet: string,
        label: string,
        sortId: number, 
        links: BaseLinkContext<BaseLinkOptions>[],
        permissions: any[] = []) 
    {
        this.id = id;
        this.links = links;
        this.label = label;
        this.sortId = sortId;
        this.groupSet = groupSet;
        this.permissions = permissions;
    }
}