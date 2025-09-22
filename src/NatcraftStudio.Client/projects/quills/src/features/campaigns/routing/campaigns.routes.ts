import { Route } from "@angular/router";

export const CAMPAIGN_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/campaign-list-page/campaign-list-page').then(page => page.CampaignListPage)
    },

    {
        path: 'new',
        loadComponent: () => import('../pages/campaign-add-edit-page/campaign-add-edit-page').then(page => page.CampaignAddEditPage)
    },

    {
        path: 'deleted',
        loadComponent: () => import('../pages/campaign-deleted-page/campaign-deleted-page').then(page => page.CampaignDeletedPage)
    }

    // {
    //     path: ':campaignId',
    //     loadComponent: () => import('../../../shared/pages/campaign-detail-base-page/campaign-detail-base-page').then(page => page.CampaignDetailBasePage),
    //     children: [
    //         {
    //             path: 'overview',
    //             loadComponent: () => import('../../../features/campaigns/pages/campaign-overview-page/campaign-overview-page').then(page => page.CampaignOverviewPage)
    //         },

    //         {
    //             path: 'invites',
    //             loadComponent: () => import('../../../features/invites/pages/campaign-invites-shell-page/campaign-invites-shell-page').then(page => page.CampaignInvitesShellPage),
    //             loadChildren: () => import('../../../features/invites/routing/invites.routing').then(config => config.CAMPAIGN_INVITE_ROUTES)
    //         },

    //         {
    //             path: 'stories',
    //             loadComponent: () => import('../../../features/stories/pages/stories-list-page/stories-list-page').then(page => page.StoriesListPage),
    //         },

    //         {
    //             path: 'sessions',
    //             loadComponent: () => import('../../../features/sessions/pages/sessions-list-page/sessions-list-page').then(page => page.SessionsListPage),
    //         },

    //         {
    //             path: 'edit',
    //             loadComponent: () => import('../../../features/campaigns/pages/campaign-add-edit-page/campaign-add-edit-page').then(page => page.CampaignAddEditPage)
    //         },

    //         {
    //             path: 'characters',
    //             loadChildren: () => import('../../../features/characters/routing/characters.routing').then(config => config.CHARACTER_ROUTES)
    //         },

    //         {
    //             path: 'factions',
    //             loadChildren: () => import('../../../features/factions/routing/factions.routes').then(config => config.FACTIONS_ROUTES)
    //         },

    //         {
    //             path: 'locations',
    //             loadChildren: () => import('../../../features/locations/routing/locations.routes').then(config => config.LOCATIONS_ROUTES)
    //         },

    //                     {
    //             path: 'artefacts',
    //             loadChildren: () => import('../../../features/artefacts/routing/artefacts.routes').then(config => config.ARTEFACTS_ROUTES)
    //         }
    //     ]
    // }
]