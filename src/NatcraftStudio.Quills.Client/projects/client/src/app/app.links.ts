import { Group, IGroup, NavLinkContext } from "@nat/ui";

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

export const sidebarLinkGroups: IGroup[] = [
    // new Group(
    //     crypto.randomUUID(),
    //     LinkGroupSet.Main,
    //     LinkGroupLabel.General,
    //     0,
    //     [
    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "Campaigns",
    //             "icon-campaigns",
    //             { route: "campaigns" }
    //         ),

    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "My Invites",
    //             "icon-invites-list",
    //             { route: "my-invites" }
    //         ),
    //     ],
    //     [0, 1]
    // ),

    // new Group(
    //     crypto.randomUUID(),
    //     LinkGroupSet.Campaign,
    //     LinkGroupLabel.Campaign,
    //     1,
    //     [
    //         NavLinkContext.createSidebarLinkContext(
    //             [0],
    //             "Invites",
    //             "icon-invites-list",
    //             { route: "invites" }
    //         ),

    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "Libraries",
    //             "icon-cloud-share",
    //             { route: "libraries" }
    //         ),

    //         NavLinkContext.createSidebarLinkContext(
    //             [0],
    //             "Stories",
    //             "icon-stories",
    //             { route: "stories" }
    //         )
    //     ],
    //     [0, 1]
    // ),

    // new Group(
    //     crypto.randomUUID(),
    //     LinkGroupSet.Campaign,
    //     LinkGroupLabel.Library,
    //     2,
    //     [
    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "Characters",
    //             "icon-characters",
    //             { route: "characters" }
    //         ),

    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "Factions",
    //             "icon-factions",
    //             { route: "factions" }
    //         ),

    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "Locations",
    //             "icon-locations",
    //             { route: "locations" }
    //         ),

    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "Artefacts",
    //             "icon-artefacts",
    //             { route: "artefacts" }
    //         )
    //     ],
    //     [0, 1]
    // ),

    // new Group(
    //     crypto.randomUUID(),
    //     LinkGroupSet.Main,
    //     LinkGroupLabel.Library,
    //     9,
    //     [
    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             "Help",
    //             "icon-help",
    //             { route: "help" }
    //         ),

    //         NavLinkContext.createSidebarLinkContext(
    //             [0, 1],
    //             `Releases`,
    //             "icon-releases",
    //             { route: "release-notes" }
    //         )
    //     ],
    //     [0, 1]
    // )
]