export interface IGroup<TLink> {
    id: string;
    links: TLink[];
    readonly groupName: string;
}

export interface ILabeledLinkGroup {
    readonly label: string;
}

export interface ISortableLinkGroup {
    readonly sortId: number;
}

export interface ILinkGroup<TLink> extends
    IGroup<TLink>, ILabeledLinkGroup, ISortableLinkGroup {}

export class LinkGroup<TLink> implements ILinkGroup<TLink> {
    id: string;
    links: TLink[];
    label: string;
    sortId: number;
    groupName: string;

    constructor(id: string, links: TLink[], label: string, sortId: number, groupName: string) {
        this.id = id;
        this.links = links;
        this.label = label;
        this.sortId = sortId;
        this.groupName = groupName;
    }

}