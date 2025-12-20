import { Routes } from '@angular/router';
import { authenticationGuard } from '../authentication/authentication.guard';
import { hasAccessRoleGuard } from '@nat/ui';
import { AssetCode } from '../features/assets/__shared/models/asset.enum';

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
                data: { breadcrumb: 'My Invites', accessRole: [0, 1] },
                loadChildren: () => import('../features/invites/__common/invites-inbox.routes').then(routes => routes.INVITES_INBOC_ROUTES)
            },

            {
                path: 'campaigns',
                data: { breadcrumb: 'Campaigns', accessRole: [0, 1] },
                loadChildren: () => import('../features/campaigns/__common/campaign.routes').then(routes => routes.CAMPAIGN_ROUTES)
            },

            {
                path: 'campaigns/:campaignId',
                data: { breadcrumb: 'Selected', accessRole: [0, 1] },
                children: [
                    {
                        path: '',
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../features/campaigns/__common/campaign-detail.routes').then(routes => routes.CAMPAIGN_DETAIL_ROUTES)
                    },

                    {
                        path: 'invites',
                        data: { breadcrumb: 'Invites', accessRole: [0] },
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../features/invites/__common/invites-outbox.routes').then(routes => routes.INVITES_OUTBOX__ROUTES)
                    },

                    {
                        path: 'stories',
                        data: { breadcrumb: 'Stories', accessRole: [0] },
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../modules/stories/routes/stories.routes').then(routes => routes.STORIES_ROUTES)
                    },

                    {
                        path: 'libraries',
                        data: { breadcrumb: 'Libraries', accessRole: [0, 1] },
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../modules/libraries/routes/libraries.routes').then(routes => routes.LIBRATIES_ROUTES)
                    },

                    {
                        path: 'characters',
                        data: { breadcrumb: 'Characters', assetCode: AssetCode.Character, accessRole: [0, 1] },
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../features/assets/__common/routes/characters/characters.routes').then(routes => routes.CHARACTERS_ROUTES)
                    },

                    {
                        path: 'factions',
                        data: { breadcrumb: 'Factions', assetCode: AssetCode.Faction, accessRole: [0, 1] },
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../features/assets/__common/routes/factions/factions.routes').then(routes => routes.FACTIONS_ROUTES)
                    },

                    {
                        path: 'locations',
                        data: { breadcrumb: 'Locations', assetCode: AssetCode.Location, accessRole: [0, 1] },
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../features/assets/__common/routes/locations/locations.routes').then(routes => routes.LOCATIONS_ROUTES)
                    },

                    {
                        path: 'artefacts',
                        data: { breadcrumb: 'Artefacts', assetCode: AssetCode.Artefact, accessRole: [0, 1] },
                        canActivate: [hasAccessRoleGuard],
                        loadChildren: () => import('../features/assets/__common/routes/artefacts/artefacts.routes').then(routes => routes.ARTEFACTS_ROUTES)
                    }
                ]
            },

            {
                path: 'help',
                data: { breadcrumb: 'Help', accessRole: [0, 1] },
                loadChildren: () => import('../modules/help/routes/help.routes').then(routes => routes.HELP_ROUTES)
            },

            {
                path: 'release-notes',
                data: { breadcrumb: 'Release Notes', accessRole: [0, 1] },
                loadChildren: () => import('../modules/release-notes/routes/release-notes.routes').then(routes => routes.RELEASE_NOTES_ROUTES)
            }
        ]
    }
];
