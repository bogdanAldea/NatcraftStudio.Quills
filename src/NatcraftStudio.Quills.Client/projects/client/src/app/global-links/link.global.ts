import { Group, IGroup, Link, NavLinkContext } from "@nat/ui";

export class LinkGroupSet {
    public static Main = "Main";
    public static Campaign = "Campaign";
}

export class LinkGroupLabel {
    public static General = "General";
    public static Campaign = "Campaign";
    public static Library = "Library";
    public static Support = "Support";
}

export const globalLinks: ReadonlyArray<IGroup> = [
    new Group(
        LinkGroupSet.Main,
        LinkGroupLabel.General,
        0,
        [
            new NavLinkContext(
                new Link(),
                "",
                {route: "campaigns"}
            ).asSidebarLink({
                permissions: [],
                label: "Campaigns",
                icon: "icon-campaigns"
            }),

            new NavLinkContext(
                new Link(),
                "",
                {route: "my-invites"}
            ).asSidebarLink({
                permissions: [],
                label: "My Invites",
                icon: "icon-invites-list"
            }),
        ],
        []        
    ),

    new Group(
        LinkGroupSet.Campaign,
        LinkGroupLabel.Campaign,
        0,
        [
            new NavLinkContext(
                new Link(),
                "",
                {route: "invites"}
            ).asSidebarLink({
                permissions: [],
                label: "Invites",
                icon: "icon-invites-list"
            }),

            new NavLinkContext(
                new Link(),
                "",
                {route: "libraies"}
            ).asSidebarLink({
                permissions: [],
                label: "Libraries",
                icon: "icon-cloud-share"
            }),

            new NavLinkContext(
                new Link(),
                "",
                {route: "stories"}
            ).asSidebarLink({
                permissions: [],
                label: "Stories",
                icon: "icon-stories"
            }),
        ],
        []        
    ),

    new Group(
        LinkGroupSet.Campaign,
        LinkGroupLabel.Library,
        0,
        [
            new NavLinkContext(
                new Link(),
                "",
                {route: "characters"}
            ).asSidebarLink({
                permissions: [],
                label: "Characters",
                icon: "icon-characters"
            }),

            new NavLinkContext(
                new Link(),
                "",
                {route: "factions"}
            ).asSidebarLink({
                permissions: [],
                label: "Factions",
                icon: "icon-factions"
            }),

            new NavLinkContext(
                new Link(),
                "",
                {route: "locations"}
            ).asSidebarLink({
                permissions: [],
                label: "Locations",
                icon: "icon-locations"
            }),

            new NavLinkContext(
                new Link(),
                "",
                {route: "artefacts"}
            ).asSidebarLink({
                permissions: [],
                label: "Artefacts",
                icon: "icon-artefacts"
            }),
        ],
        []        
    ),

    new Group(
        LinkGroupSet.Main,
        LinkGroupLabel.Support,
        0,
        [
            new NavLinkContext(
                new Link(),
                "",
                {route: "help"}
            ).asSidebarLink({
                permissions: [],
                label: "Help",
                icon: "icon-help"
            }),

            new NavLinkContext(
                new Link(),
                "",
                {route: "release-notes"}
            ).asSidebarLink({
                permissions: [],
                label: "Releases",
                icon: "release-notes"
            }),
        ],
        []        
    ),
]