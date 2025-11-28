import { inject, Injectable } from "@angular/core";
import { LibraryProxy } from "../proxies/library.proxy";
import { Group, IGroup, Link, NavLinkContext } from "@nat/ui";

@Injectable()
export class LibraryShellLinkGroup {
    private readonly proxy = inject(LibraryProxy);

    group(): IGroup {
        return new Group(
            "Library Shell",
            "Library",
            1,
            [
                new NavLinkContext(new Link(), "nav-link", { route: 'new' }).asQuickLink({
                    permissions: [0, 1],
                    icon: 'icon-add',
                    label: 'New Library',
                    description: "Create a brand new campaign and get your players together."
                }),

                new NavLinkContext(new Link(), "nav-link", { route: '' }).asQuickLink({
                    permissions: [0, 1],
                    icon: 'icon-search',
                    label: 'Search Library',
                    description: "Create a brand new campaign and get your players together."
                }),

                new NavLinkContext(new Link(), "nav-link", { route: '' }).asQuickLink({
                    permissions: [0, 1],
                    icon: 'icon-bin',
                    label: 'Deleted',
                    description: "Create a brand new campaign and get your players together."
                }),
            ]
        )
    }
}