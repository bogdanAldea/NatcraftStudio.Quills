import { C } from '@angular/cdk/keycodes';
import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'main',
        pathMatch: 'full'
    },

    {
        path: 'main',
        children: [
            {
                path: '',
                loadComponent: () => import('../features/home/pages/home-page/home-page').then(page => page.HomePage), 
            },

            {
                path: 'my-invites',
                loadChildren: () => import('../features/invites/routing/invites.routing').then(config => config.USER_INVITE_ROUTES)
            },

            {
                path: 'campaigns',
                loadComponent: () => import('../features/campaigns/pages/campaign-shell-page/campaign-shell-page').then(page => page.CampaignShellPage),
                loadChildren: () => import('../features/campaigns/routing/campaigns.routes').then(config => config.CAMPAIGN_ROUTES)
            },

            {
                path: 'campaigns/:campaignId',
                loadComponent: () => import('../features/campaigns/pages/campaign-detail-base-page/campaign-detail-base-page').then(page => page.CampaignDetailBasePage),
                children: [
                    {
                        path: 'edit',
                        loadComponent: () => import('../features/campaigns/pages/campaign-add-edit-page/campaign-add-edit-page').then(page => page.CampaignAddEditPage)
                    },

                    {
                        path: 'overview',
                        loadComponent: () => import('../features/campaigns/pages/campaign-overview-page/campaign-overview-page').then(page => page.CampaignOverviewPage),
                    },

                    {
                        path: 'sessions',
                        loadComponent: () => import('../features/sessions/pages/sessions-shell-page/sessions-shell-page').then(page => page.SessionsShellPage),
                        loadChildren: () => import('../features/invites/routing/invites.routing').then(config => config.USER_INVITE_ROUTES)
                    },

                    {
                        path: 'stories',
                        loadComponent: () => import('../features/stories/pages/stories-shell-page/stories-shell-page').then(page => page.StoriesShellPage),
                        loadChildren: () => import('../features/invites/routing/invites.routing').then(config => config.USER_INVITE_ROUTES)
                    },

                    {
                        path: 'invites',
                        loadComponent: () => import('../features/invites/pages/campaign-invites-shell-page/campaign-invites-shell-page').then(page => page.CampaignInvitesShellPage),
                        loadChildren: () => import('../features/invites/routing/invites.routing').then(config => config.USER_INVITE_ROUTES)
                    },

                    {
                        path: 'characters',
                        loadComponent: () => import('../features/characters/pages/characters-shell-page/characters-shell-page').then(page => page.CharactersShellPage),
                        loadChildren: () => import('../features/characters/routing/characters.routing').then(config => config.CHARACTER_ROUTES)
                    },

                    {
                        path: 'factions',
                        loadComponent: () => import('../features/factions/pages/factions-shell-page/factions-shell-page').then(page => page.FactionsShellPage),
                        loadChildren: () => import('../features/factions/routing/factions.routes').then(config => config.FACTIONS_ROUTES)
                    },

                    {
                        path: 'locations',
                        loadComponent: () => import('../features/locations/pages/locations-shell-page/locations-shell-page').then(page => page.LocationsShellPage),
                        loadChildren: () => import('../features/locations/routing/locations.routes').then(config => config.LOCATIONS_ROUTES)
                    },

                    {
                        path: 'artefacts',
                        loadComponent: () => import('../features/artefacts/pages/artefacts-shell-page/artefacts-shell-page').then(page => page.ArtefactsShellPage),
                        loadChildren: () => import('../features/artefacts/routing/artefacts.routes').then(config => config.ARTEFACTS_ROUTES)
                    },
                ]
            },

            {
                path: 'campaigns/:campaignId/characters/:characterId',
                loadComponent: () => import('../features/characters/pages/character-detail-shell-page/character-detail-shell-page').then(page => page.CharacterDetailShellPage),
                loadChildren: () => import('../features/characters/routing/characters.routing').then(config => config.CHARACTER_DETAIL_ROUTES)
            },

            {
                path: 'campaigns/:campaignId/artefacts/:artefactId',
                loadComponent: () => import('../features/artefacts/pages/artefact-detail-shell-page/artefact-detail-shell-page').then(page => page.ArtefactDetailShellPage),
                loadChildren: () => import('../features/artefacts/routing/artefacts.routes').then(config => config.ARTEFACT_DETAIL_ROUTES)
            },

            {
                path: 'campaigns/:campaignId/locations/:locationId',
                loadComponent: () => import('../features/locations/pages/location-detail-shell-page/location-detail-shell-page').then(page => page.LocationDetailShellPage),
                loadChildren: () => import('../features/locations/routing/locations.routes').then(config => config.LOCATIONS_DETAIL_ROUTES)
            },

            {
                path: 'campaigns/:campaignId/factions/:factionId',
                loadComponent: () => import('../features/factions/pages/faction-detail-shell-page/faction-detail-shell-page').then(page => page.FactionDetailShellPage),
                loadChildren: () => import('../features/factions/routing/factions.routes').then(config => config.FACTIONS_DETAIL_ROUTES)
            },

            {
                path: 'help',
                loadComponent: () => import('../features/help/help-page/help-page').then(page => page.HelpPage)
            },

            {
                path: 'releases',
                loadComponent: () => import('../features/releases/releases-page/releases-page').then(page => page.ReleasesPage)
            },
        ]
    },
];
