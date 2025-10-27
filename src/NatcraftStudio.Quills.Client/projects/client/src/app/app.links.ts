import { Group, IGroup, ILink, LinkResult, NavigationalLink } from "@nat/ui";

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

export const linkGroups: IGroup<ILink<LinkResult>>[] = [
    new Group(
        "bf4ede83-8f85-4ac7-aa10-fbf669a9e5c8",
        LinkGroupLabel.General,
        LinkGroupSet.Main,
        0,
        [
            NavigationalLink.createNotScoped(
                "a48fa5c8-ce6f-428a-85b8-d53ea0c7b768",
                "icon-campaigns",
                "Campaigns",
                "campaigns"
            ),

            NavigationalLink.createNotScoped(
                "c6d769d4-f0d2-4ecd-9eda-b31916ad75fe",
                "icon-invites-list",
                "My Invites",
                "my-invites"
            ),
        ],        
    ),

    new Group(
        "e8aa68d4-8fed-41e7-93d5-3ac3f1f09c51",
        LinkGroupLabel.Campaign,
        LinkGroupSet.Campaign,
        1,
        [
            NavigationalLink.createNotScoped(
                "916f176d-89f8-4756-8a72-cd047b7b6c1f",
                "icon-overview",
                "Overview",
                "overview"
            ), 

            NavigationalLink.createNotScoped(
                "85bdc58c-990e-4e22-a703-934a3094c0c2",
                "icon-stories",
                "Stories",
                "stories"
            ),

            NavigationalLink.createNotScoped(
                "9de16026-c62b-4980-a8f0-8850ace06d13",
                "icon-cloud-share",
                "Libraries",
                "libraries"
            ),

            NavigationalLink.createNotScoped(
                "a578f7fb-cae0-4568-9c9b-f3a5b3980650",
                "icon-invites-list",
                "Invites",
                "invites"
            ),
        ]
    ),

        new Group(
        "9ad3ad94-cf1e-4b09-8e51-96180743bcfe",
        LinkGroupLabel.Library,
        LinkGroupSet.Campaign,
        2,
        [
            NavigationalLink.createNotScoped(
                "d90717d8-2673-4e0e-91d4-de678b865c7a",
                "icon-characters",
                "Characters",
                "characters",
                undefined,
                "character"
            ), 

            NavigationalLink.createNotScoped(
                "6e828a76-7f7d-4b5d-afdf-00b4eac62bfc",
                "icon-factions",
                "Factions",
                "factions",
                undefined,
                "faction"
            ),

            NavigationalLink.createNotScoped(
                "446d943a-2b68-42f6-b9d7-08c10c975ae2",
                "icon-locations",
                "Locations",
                "locations",
                undefined,
                "location"
            ),

            NavigationalLink.createNotScoped(
                "6bab0ee3-70e6-4b61-b496-153940ddc9a3",
                "icon-artefacts",
                "Artefacts",
                "artefacts",
                undefined,
                "artefact"
            ),
        ]
    ),

    new Group(
        "ce097892-c9d6-406f-b75d-276da8022315",
        LinkGroupLabel.Support,
        LinkGroupSet.Main,
        9,
        [
            NavigationalLink.createNotScoped(
                "31e1dc04-242a-44c4-b3c1-bf214b656c55",
                "icon-help",
                "Help",
                "help"
            ), 

            NavigationalLink.createNotScoped(
                "c8deacbb-88ed-465e-9f24-1496e8255a07",
                "icon-releases",
                "Releases",
                "release-notes"
            ),
        ]
    )        
]