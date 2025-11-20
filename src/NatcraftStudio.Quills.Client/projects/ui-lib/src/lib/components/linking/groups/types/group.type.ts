import { AbstractLinkContext } from "../../types/abstract-link/abstract-link.type";
import { BaseLinkOptions } from "./group.abstract";

export class Group {
    readonly permissions: any[] = [];
    readonly id: string;
    readonly groupSet: string;
    readonly label: string;
    readonly sortId: number;
    readonly links: AbstractLinkContext<BaseLinkOptions>[];

    constructor(
        groupSet: string,
        label: string,
        sortId: number, 
        links: AbstractLinkContext<BaseLinkOptions>[],
        permissions: any[] = []) 
    {
        this.id = crypto.randomUUID();
        this.links = links;
        this.label = label;
        this.sortId = sortId;
        this.groupSet = groupSet;
        this.permissions = permissions;
    }
}