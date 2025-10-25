import { Route } from "@angular/router";

export const CAMPAIGN_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/campaigns-list-page/campaigns-list-page').then(component => component.CampaignsListPage)
    },

    {
        path: 'new',
        loadComponent: () => import('../pages/campaigns-form-page/campaigns-form-page').then(component => component.CampaignsFormPage)
    },

    {
        path: ':campaignId',
        children: [
            {
                path: 'overview',
                loadComponent: () => import('../pages/campaigns-overview-page/campaigns-overview-page').then(component => component.CampaignsOverviewPage)
            },

            {
                path: 'invites',
                loadChildren: () => import('../../invites/routes/invites.routes').then(routes => routes.CAMPAIGN_INVITES_ROUTES)
            },

            {
                path: 'libraries',
                loadChildren: () => import('../../libraries/routes/libraries.routes').then(routes => routes.LIBRATIES_ROUTES)
            },

            {
                path: 'stories',
                loadChildren: () => import('../../stories/routes/stories.routes').then(routes => routes.STORIES_ROUTES)
            },

            {
                path: 'characters',
                loadChildren: () => import('../../assets/characters/routes/characters.routes').then(routes => routes.CHARACTERS_ROUTES)
            },

            {
                path: 'factions',
                loadChildren: () => import('../../assets/factions/routes/factions.routes').then(routes => routes.FACTIONS_ROUTES)
            },

            {
                path: 'locations',
                loadChildren: () => import('../../assets/locations/routes/locations.routes').then(routes => routes.LOCATIONS_ROUTES)
            },

            {
                path: 'artefacts',
                loadChildren: () => import('../../assets/artefacts/routes/artefacts.routes').then(routes => routes.ARTEFACTS_ROUTES)
            }
        ]
    }
]