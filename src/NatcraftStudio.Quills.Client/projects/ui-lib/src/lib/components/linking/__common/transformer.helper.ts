import { NavLinkContext } from "../types/nav-link/nav-link.type";
import { BaseLinkOptions } from "../groups/types/group.abstract";
import { AbstractLinkContext } from "../linking.index";
import { NavLinkOptions } from "../types/nav-link/nav-link.options";
import { Group } from "../groups/types/group.type";
import { L } from "@angular/cdk/keycodes";

export class LinkTransformer {
    private readonly absolutePath: string;
    private readonly filters: any[] = [];
    private readonly linkFilters: any[] = [];

    constructor(absolutePath: string) {
        this.absolutePath = absolutePath;
    }

    setFilter(filter: any) {
        this.filters.push(filter);
        return this;
    }

    setLinkFilter(filter: any) {
        this.linkFilters.push(filter);
        return this;
    }

    fromGroups(groups: ReadonlyArray<Group>): ReadonlyArray<Group> {
        const newGroups =  groups
            .filter(group => this.filters.every(predicate => predicate(group)))
            .map(oldGroup => new Group(oldGroup.groupSet, oldGroup.label, oldGroup.sortId, this.fromLinks(oldGroup.links), oldGroup.permissions))

        return newGroups;
    }

    fromLinks(links: ReadonlyArray<AbstractLinkContext<BaseLinkOptions>>): AbstractLinkContext<BaseLinkOptions>[] {
        const newLinks =  links
            .filter(link => this.linkFilters.every(predicate => predicate(link)))
            .map(link => {
                if (link.kind === 'nav-link') {
                    var navLink = link as AbstractLinkContext<NavLinkOptions>;
                    return new NavLinkContext(navLink.baseModel, navLink.kind, {route: `${this.absolutePath}/${navLink.options.route}`})
                }

                return link;
            })
        
        return newLinks;
    }
}