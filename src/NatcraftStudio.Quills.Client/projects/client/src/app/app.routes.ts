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
                loadChildren: () => import('../modules/invites/routes/invites.routes').then(routes => routes.USER_INVITES_ROUTES)
            },

            {
                path: 'campaigns',
                loadChildren: () => import('../modules/campaigns/routes/campaigns.routes').then(routes => routes.CAMPAIGN_ROUTES)
            },

            {
                path: 'campaigns/:campaignId',
                children: [
                    {
                        path: '',
                        loadChildren: () => import('../modules/campaigns/routes/campaigns.routes').then(routes => routes.CAMPAIGN_DETAIL_ROUTES)
                    },

                    {
                        path: 'invites',
                        loadChildren: () => import('../modules/invites/routes/invites.routes').then(routes => routes.CAMPAIGN_INVITES_ROUTES)
                    },

                    {
                        path: 'stories',
                        loadChildren: () => import('../modules/stories/routes/stories.routes').then(routes => routes.STORIES_ROUTES)
                    },

                    {
                        path: 'libraries',
                        loadChildren: () => import('../modules/libraries/routes/libraries.routes').then(routes => routes.LIBRATIES_ROUTES)
                    },

                    {
                        path: 'characters',
                        loadChildren: () => import('../modules/assets/characters/routes/characters.routes').then(routes => routes.CHARACTERS_ROUTES)
                    },

                    {
                        path: 'factions',
                        loadChildren: () => import('../modules/assets/factions/routes/factions.routes').then(routes => routes.FACTIONS_ROUTES)
                    },

                    {
                        path: 'locations',
                        loadChildren: () => import('../modules/assets/locations/routes/locations.routes').then(routes => routes.LOCATIONS_ROUTES)
                    },

                    {
                        path: 'artefacts',
                        loadChildren: () => import('../modules/assets/artefacts/routes/artefacts.routes').then(routes => routes.ARTEFACTS_ROUTES)
                    }
                ]
            },

            {
                path: 'help',
                loadChildren: () => import('../modules/help/routes/help.routes').then(routes => routes.HELP_ROUTES)
            },

            {
                path: 'release-notes',
                loadChildren: () => import('../modules/release-notes/routes/release-notes.routes').then(routes => routes.RELEASE_NOTES_ROUTES)
            }
        ]
    }
];
