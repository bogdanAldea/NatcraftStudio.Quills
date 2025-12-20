import { Route } from '@angular/router';

export const CAMPAIGN_DETAIL_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../campaign-shell/campaign-shell').then(component => component.CampaignShell),
        children: [
            {
                path: '',
                redirectTo: 'overview',
                pathMatch: 'full'
            },

            {
                path: 'overview',
                data: { breadcrumb: 'Overview', accessRole: [0, 1] },
                loadComponent: () => import('../campaign-overview/campaign-overview').then(component => component.CampaignOverview)
            },

            {
                path: 'edit',
                data: {isEditMode: true, breadcrumb: 'Edit', accessRole: [0]},
                loadComponent: () => import('../campaign-editor/campaign-editor').then(component => component.CampaignEditor)
            },

            {
                path: 'settings',
                data: { breadcrumb: 'Settings', accessRole: [0] },
                loadComponent: () => import('../campaign-settings/campaign-settings').then(component => component.CampaignSettings)
            },
        ]
    }
]