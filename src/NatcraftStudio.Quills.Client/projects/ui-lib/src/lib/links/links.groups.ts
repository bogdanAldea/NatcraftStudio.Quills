export interface BaseIdGroup<TLink> {
    readonly id: string;
    readonly links: TLink[];
    readonly groupSet: string;
}

export interface BaseSortGroup {
    readonly sortId: number;
}

export interface BaseLabeledGroup {
    readonly label: string;
}

export interface IGroup<TLink> extends BaseIdGroup<TLink>, BaseLabeledGroup, BaseSortGroup {}

export class Group<TLink> implements IGroup<TLink> {
    readonly id: string;
    readonly links: TLink[];
    readonly groupSet: string;
    readonly label: string;
    readonly sortId: number;

    constructor(
        id: string, 
        label: string,
        groupSet: string,
        sortId: number, 
        links: TLink[]) 
    {
        this.id = id;
        this.links = links;
        this.label = label;
        this.sortId = sortId;
        this.groupSet = groupSet;
    }
}