import { Route } from "@angular/router";
import { unsavedChangesGuard } from "@nat/utils";

export const CAMPAIGN_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/campaigns-shell-page/campaigns-shell-page').then(component => component.CampaignsShellPage),
        children: [
            {
                path: '',
                loadComponent: () => import('../pages/campaigns-list-page/campaigns-list-page').then(component => component.CampaignsListPage)
            },

            {
                path: 'new',
                canDeactivate: [unsavedChangesGuard],
                loadComponent: () => import('../pages/campaigns-form-page/campaigns-form-page').then(component => component.CampaignsFormPage)
            }
        ]
    }
]

export const CAMPAIGN_DETAIL_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/campaigns-detail-shell-page/campaigns-detail-shell-page').then(component => component.CampaignsDetailShellPage),
        children: [
            {
                path: 'overview',
                loadComponent: () => import('../pages/campaigns-overview-page/campaigns-overview-page').then(component => component.CampaignsOverviewPage)
            },

            {
                path: 'edit',
                data: {isEditMode: true},
                loadComponent: () => import('../pages/campaigns-form-page/campaigns-form-page').then(component => component.CampaignsFormPage)
            },

            {
                path: 'delete',
                loadComponent: () => import('../pages/campaign-delete-page/campaign-delete-page').then(component => component.CampaignDeletePage)
            },
        ]
    }

    // {
    //     path: 'invites',
    //     loadComponent: () => import('../../invites/pages/invites-shell-page/invites-shell-page').then(component => component.InvitesShellPage),
    //     loadChildren: () => import('../../invites/routes/invites.routes').then(routes => routes.CAMPAIGN_INVITES_ROUTES)
    // },

    // {
    //     path: 'libraries',
    //     loadChildren: () => import('../../libraries/routes/libraries.routes').then(routes => routes.LIBRATIES_ROUTES)
    // },

    // {
    //     path: 'stories',
    //     loadChildren: () => import('../../stories/routes/stories.routes').then(routes => routes.STORIES_ROUTES)
    // },

    // {
    //     path: 'characters',
    //     loadComponent: () => import('../../assets/pages/asset-shell-page/asset-shell-page').then(component => component.AssetShellPage),
    //     loadChildren: () => import('../../assets/characters/routes/characters.routes').then(routes => routes.CHARACTERS_ROUTES)
    // },

    // {
    //     path: 'factions',
    //     loadComponent: () => import('../../assets/pages/asset-shell-page/asset-shell-page').then(component => component.AssetShellPage),
    //     loadChildren: () => import('../../assets/factions/routes/factions.routes').then(routes => routes.FACTIONS_ROUTES)
    // },

    // {
    //     path: 'locations',
    //     loadComponent: () => import('../../assets/pages/asset-shell-page/asset-shell-page').then(component => component.AssetShellPage),
    //     loadChildren: () => import('../../assets/locations/routes/locations.routes').then(routes => routes.LOCATIONS_ROUTES)
    // },

    // {
    //     path: 'artefacts',
    //     loadComponent: () => import('../../assets/pages/asset-shell-page/asset-shell-page').then(component => component.AssetShellPage),
    //     loadChildren: () => import('../../assets/artefacts/routes/artefacts.routes').then(routes => routes.ARTEFACTS_ROUTES)
    // }
]