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
                "nav-link",
                {route: "campaigns"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Campaigns",
                icon: "icon-campaigns"
            }),

            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "my-invites"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "My Invites",
                icon: "icon-invites-list"
            }),
        ],
        [0, 1]        
    ),

    new Group(
        LinkGroupSet.Campaign,
        LinkGroupLabel.Campaign,
        1,
        [
            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "invites"}
            ).asSidebarLink({
                permissions: [0],
                label: "Invites",
                icon: "icon-invites-list"
            }),

            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "libraries"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Libraries",
                icon: "icon-cloud-share"
            }),

            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "stories"}
            ).asSidebarLink({
                permissions: [0],
                label: "Stories",
                icon: "icon-stories"
            }),
        ],
        [0, 1]          
    ),

    new Group(
        LinkGroupSet.Campaign,
        LinkGroupLabel.Library,
        2,
        [
            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "characters"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Characters",
                icon: "icon-characters"
            }),

            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "factions"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Factions",
                icon: "icon-factions"
            }),

            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "locations"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Locations",
                icon: "icon-locations"
            }),

            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "artefacts"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Artefacts",
                icon: "icon-artefacts"
            }),
        ],
       [0, 1]         
    ),

    new Group(
        LinkGroupSet.Main,
        LinkGroupLabel.Support,
        3,
        [
            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "help"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Help",
                icon: "icon-help"
            }),

            new NavLinkContext(
                new Link(),
                "nav-link",
                {route: "release-notes"}
            ).asSidebarLink({
                permissions: [0, 1],
                label: "Releases",
                icon: "release-notes"
            }),
        ],
        [0, 1]         
    ),
]