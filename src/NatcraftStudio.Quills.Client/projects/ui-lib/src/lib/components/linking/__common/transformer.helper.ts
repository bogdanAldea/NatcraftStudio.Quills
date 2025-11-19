import { NavLinkContext } from "../types/nav-link/nav-link.type";
import { BaseLinkOptions } from "../groups/types/group.abstract";
import { AbstractLinkContext } from "../linking.index";
import { NavLinkOptions } from "../types/nav-link/nav-link.options";
import { Group } from "../groups/types/group.type";

export class LinkTransformer {
    private readonly absolutePath: string;
    private readonly filters: any[] = [];

    constructor(absolutePath: string) {
        this.absolutePath = absolutePath;
    }

    setFilter(filter: any) {
        this.filters.push(filter);
        return this;
    }

    fromGroups(groups: ReadonlyArray<Group>): ReadonlyArray<Group> {
        return groups
            .filter(group => this.filters.every(predicate => predicate(group)))
            .map(oldGroup => new Group(oldGroup.groupSet, oldGroup.label, oldGroup.sortId, this.fromLinks(oldGroup.links), oldGroup.permissions))
    }

    fromLinks(links: ReadonlyArray<AbstractLinkContext<BaseLinkOptions>>): AbstractLinkContext<BaseLinkOptions>[] {
        return links
            .filter(link => link.kind === 'nav-link' && !link.baseModel.isScoped)
            .map(link => {
                var navLink = link as AbstractLinkContext<NavLinkOptions>;
                return new NavLinkContext(navLink.baseModel, navLink.kind, {route: `${this.absolutePath}/${navLink.options.route}`})
            })
    }
}