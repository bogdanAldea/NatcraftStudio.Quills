import { Route } from '@angular/router';

export const CAMPAIGN_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../campaigns-shell/campaigns-shell').then(component => component.CampaignsShell),
        children: [
            {
                path: '',
                data: { breadcrumb: 'All' },
                loadComponent: () => import('../campaign-browser/campaign-browser').then(component => component.CampaignBrowser)
            },

            {
                path: 'new',
                data: { breadcrumb: 'New' },
                loadComponent: () => import('../campaign-editor/campaign-editor').then(component => component.CampaignEditor)
            }
        ]
    }
]