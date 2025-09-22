import {ILink, ILinkGroup, LinkGroup, LinkResult, NavigationalIconLink, Sidebar} from '@shared/natcraft-ui';

export class QuillsGroupNames {
    public static Main = "Main";
    public static Campaign = "Campaign";
}


export const QuillsLinkGroups: ILinkGroup<ILink<LinkResult>>[] = [
    new LinkGroup(
        "bf4ede83-8f85-4ac7-aa10-fbf669a9e5c8",
        [
            new NavigationalIconLink({
                id: "916f176d-89f8-4756-8a72-cd047b7b6c1f",
                label: "Home",
                icon: "icon-overview-outlined",
                route: "",
            }),

            new NavigationalIconLink({
                id: "c6d769d4-f0d2-4ecd-9eda-b31916ad75fe",
                label: "Campaigns",
                icon: "icon-campaigns-outlined",
                route: "campaigns",
            }),

            new NavigationalIconLink({
                id: "85bdc58c-990e-4e22-a703-934a3094c0c2",
                label: "My Invites",
                icon: "icon-envelope-add-outlined",
                route: "my-invites",
            }),
        ],
        "Main",
        0,
        QuillsGroupNames.Main,  
    ),

    new LinkGroup(
        "e8aa68d4-8fed-41e7-93d5-3ac3f1f09c51",
        [
            new NavigationalIconLink({
                id: "a48fa5c8-ce6f-428a-85b8-d53ea0c7b768",
                label: "Overview",
                icon: "icon-overview-outlined",
                route: "overview",
            }),

            new NavigationalIconLink({
                id: "a578f7fb-cae0-4568-9c9b-f3a5b3980650",
                label: "Sessions",
                icon: "icon-sessions-outlined",
                route: "sessions",
            }),

            new NavigationalIconLink({
                id: "859b7613-6169-4a1c-a92c-693f92d28bf8",
                label: "Stories",
                icon: "icon-file-outlined",
                route: "stories",
            }),
            
            new NavigationalIconLink({
                id: "8071d6f3-ec30-4261-9066-bdffe25726fc",
                label: "Invites",
                icon: "icon-envelope-add-outlined",
                route: "invites",
            }),

            new NavigationalIconLink({
                id: "0071d6f3-ec30-4261-9066-bdffe25726fc",
                label: "Edit",
                icon: "icon-envelope-add-outlined",
                route: "edit",
            }),
        ],
        "Campaign",
        1,
        QuillsGroupNames.Campaign,        
    ),

    new LinkGroup(
        "c3dfaa1c-f920-45ce-9d8f-9a67a4eb3fb7",
        [
            new NavigationalIconLink({
                id: "f7d9afba-9987-4226-9db7-ec31ce23adc8",
                label: "Characters",
                icon: "icon-overview-outlined",
                route: "characters",
            }),

            new NavigationalIconLink({
                id: "4bc33530-964d-4169-9ff6-ed82dd6deefe",
                label: "Factions",
                icon: "icon-groups-outlined",
                route: "factions",
            }),

            new NavigationalIconLink({
                id: "e18da85b-f724-46ad-a307-07363b1a3a38",
                label: "Locations",
                icon: "icon-location-outlined",
                route: "locations",
            }),
            
            new NavigationalIconLink({
                id: "f113a806-8dde-4f83-8c67-0cb8a47d7292",
                label: "Artefacts",
                icon: "icon-artefact-outlined",
                route: "artefacts",
            }),
        ],
        "Assets",
        2,
        QuillsGroupNames.Campaign        
    ),

    new LinkGroup(
        "4a769c5f-e841-4ff4-89d2-355884ae48c2",
        [
            new NavigationalIconLink({
                id: "f4b2bd5c-47cf-489c-84e8-31fc80453c4f",
                label: "Help",
                icon: "icon-help-outlined",
                route: "help",
            }),

            new NavigationalIconLink({
                id: "c45794a0-5791-461a-a57a-a1a1ea023aed",
                label: "Releases",
                icon: "icon-release-notes-outlined",
                route: "releases",
            }),
        ],
        "Support",
        99,
        QuillsGroupNames.Main        
    ),
]