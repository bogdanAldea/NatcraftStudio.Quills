import { Routes } from '@angular/router';
import { authenticationGuard } from '../authentication/authentication.guard';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'main',
        pathMatch: 'full'
    },

    {
        path: 'main',
        canActivate: [authenticationGuard],
        children: [
            {
                path: '',
                redirectTo: 'campaigns',
                pathMatch: 'full'
            },

            {
                path: 'my-invites',
                data: { breadcrumb: 'My Invites' },
                loadChildren: () => import('../modules/invites/routes/invites.routes').then(routes => routes.USER_INVITES_ROUTES)
            },

            {
                path: 'campaigns',
                data: { breadcrumb: 'Campaigns' },
                loadChildren: () => import('../modules/campaigns/routes/campaigns.routes').then(routes => routes.CAMPAIGN_ROUTES)
            },

            {
                path: 'campaigns/:campaignId',
                data: { breadcrumb: 'Selected' },
                children: [
                    {
                        path: '',
                        loadChildren: () => import('../modules/campaigns/routes/campaigns.routes').then(routes => routes.CAMPAIGN_DETAIL_ROUTES)
                    },

                    {
                        path: 'invites',
                        data: { breadcrumb: 'Invites' },
                        loadChildren: () => import('../modules/invites/routes/invites.routes').then(routes => routes.CAMPAIGN_INVITES_ROUTES)
                    },

                    {
                        path: 'stories',
                        data: { breadcrumb: 'Stories' },
                        loadChildren: () => import('../modules/stories/routes/stories.routes').then(routes => routes.STORIES_ROUTES)
                    },

                    {
                        path: 'libraries',
                        data: { breadcrumb: 'Libraries' },
                        loadChildren: () => import('../modules/libraries/routes/libraries.routes').then(routes => routes.LIBRATIES_ROUTES)
                    },

                    {
                        path: 'characters',
                        data: { breadcrumb: 'Characters' },
                        loadChildren: () => import('../modules/assets/characters/routes/characters.routes').then(routes => routes.CHARACTERS_ROUTES)
                    },

                    {
                        path: 'factions',
                        data: { breadcrumb: 'Factions' },
                        loadChildren: () => import('../modules/assets/factions/routes/factions.routes').then(routes => routes.FACTIONS_ROUTES)
                    },

                    {
                        path: 'locations',
                        data: { breadcrumb: 'Locations' },
                        loadChildren: () => import('../modules/assets/locations/routes/locations.routes').then(routes => routes.LOCATIONS_ROUTES)
                    },

                    {
                        path: 'artefacts',
                        data: { breadcrumb: 'Artefacts' },
                        loadChildren: () => import('../modules/assets/artefacts/routes/artefacts.routes').then(routes => routes.ARTEFACTS_ROUTES)
                    }
                ]
            },

            {
                path: 'help',
                data: { breadcrumb: 'Help' },
                loadChildren: () => import('../modules/help/routes/help.routes').then(routes => routes.HELP_ROUTES)
            },

            {
                path: 'release-notes',
                data: { breadcrumb: 'Release Notes' },
                loadChildren: () => import('../modules/release-notes/routes/release-notes.routes').then(routes => routes.RELEASE_NOTES_ROUTES)
            }
        ]
    }
];
