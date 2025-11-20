import { AbstractLinkContext } from "../../types/abstract-link/abstract-link.type";
import { DelegateLinkOptions } from "../../types/delegate-link/delegate-link.options";
import { DialogLinkOptions } from "../../types/dialog-link/dialog-link.options";
import { NavLinkOptions } from "../../types/nav-link/nav-link.options";

export type BaseLinkOptions = NavLinkOptions | DialogLinkOptions<any, any> | DelegateLinkOptions

export interface BaseIdGroup {
    readonly id: string;
    readonly links: AbstractLinkContext<BaseLinkOptions>[];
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

export interface IGroup 
    extends BaseIdGroup, BaseLabeledGroup, BaseSortGroup, PermissionGroup {}