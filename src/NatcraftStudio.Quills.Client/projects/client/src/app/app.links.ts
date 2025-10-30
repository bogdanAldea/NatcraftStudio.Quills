// import { Group, IGroup, ILink, LinkResult, NavigationalLink } from "@nat/ui";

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
    new Group(
        crypto.randomUUID(),
        LinkGroupSet.Main,
        LinkGroupLabel.General,
        0,
        [
            NavLinkContext.createSidebarLinkContext(
                [],
                "Campaigns",
                "icon-campaigns",
                { route: "campaigns" }
            ),

            NavLinkContext.createSidebarLinkContext(
                [],
                "My Invites",
                "icon-invites-list",
                { route: "my-invites" }
            ),
        ]
    ),

    new Group(
        crypto.randomUUID(),
        LinkGroupSet.Campaign,
        LinkGroupLabel.Campaign,
        1,
        [
            NavLinkContext.createSidebarLinkContext(
                [],
                "Invites",
                "icon-invites-list",
                { route: "invites" }
            ),

            NavLinkContext.createSidebarLinkContext(
                [],
                "Libraries",
                "icon-cloud-share",
                { route: "libraries" }
            ),

            NavLinkContext.createSidebarLinkContext(
                [],
                "Stories",
                "icon-stories",
                { route: "stories" }
            )
        ]
    ),

    new Group(
        crypto.randomUUID(),
        LinkGroupSet.Campaign,
        LinkGroupLabel.Library,
        2,
        [
            NavLinkContext.createSidebarLinkContext(
                [],
                "Characters",
                "icon-characters",
                { route: "characters" }
            ),

            NavLinkContext.createSidebarLinkContext(
                [],
                "Factions",
                "icon-factions",
                { route: "factions" }
            ),

            NavLinkContext.createSidebarLinkContext(
                [],
                "Locations",
                "icon-locations",
                { route: "locations" }
            ),

            NavLinkContext.createSidebarLinkContext(
                [],
                "Artefacts",
                "icon-artefacts",
                { route: "artefacts" }
            )
        ]
    ),

    new Group(
        crypto.randomUUID(),
        LinkGroupSet.Main,
        LinkGroupLabel.Library,
        9,
        [
            NavLinkContext.createSidebarLinkContext(
                [],
                "Help",
                "icon-help",
                { route: "help" }
            ),

            NavLinkContext.createSidebarLinkContext(
                [],
                `Releases`,
                "icon-releases",
                { route: "release-notes" }
            )
        ]
    )
]