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
                path: 'my-invites',
                loadChildren: () => import('../modules/invites/routes/invites.routes').then(routes => routes.USER_INVITES_ROUTES)
            },

            {
                path: 'campaigns',
                loadComponent: () => import('../modules/campaigns/pages/campaigns-shell-page/campaigns-shell-page').then(component => component.CampaignsShellPage),
                loadChildren: () => import('../modules/campaigns/routes/campaigns.routes').then(routes => routes.CAMPAIGN_ROUTES)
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
