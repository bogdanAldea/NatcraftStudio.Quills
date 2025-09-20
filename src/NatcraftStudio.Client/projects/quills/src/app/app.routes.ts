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
                loadComponent: () => import('../shared/pages/default-shell-page/default-shell-page').then(page => page.DefaultShellPage),
                loadChildren: () => import('../features/campaigns/routing/campaigns.routes').then(config => config.CAMPAIGN_ROUTES)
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
