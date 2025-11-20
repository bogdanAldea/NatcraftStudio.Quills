import { Route } from "@angular/router";
import { unsavedChangesGuard } from "@nat/utils";

export const CAMPAIGN_ROUTES: Route[] = [
    {
        path: '',
        // data: { breadcrumb: 'CMP' },
        loadComponent: () => import('../pages/campaigns-shell-page/campaigns-shell-page').then(component => component.CampaignsShellPage),
        children: [
            {
                path: '',
                data: { breadcrumb: 'All' },
                loadComponent: () => import('../pages/campaigns-list-page/campaigns-list-page').then(component => component.CampaignsListPage)
            },

            {
                path: 'new',
                data: { breadcrumb: 'New' },
                canDeactivate: [unsavedChangesGuard],
                loadComponent: () => import('../pages/campaigns-form-page/campaigns-form-page').then(component => component.CampaignsFormPage)
            }
        ]
    }
]

export const CAMPAIGN_DETAIL_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/campaigns-detail-shell-page/campaigns-detail-shell-page').then(component => component.CampaignsDetailShellPage),
        children: [
            {
                path: '',
                redirectTo: 'overview',
                pathMatch: 'full'
            },

            {
                path: 'overview',
                data: { breadcrumb: 'Overview', accessRole: [0, 1] },
                loadComponent: () => import('../pages/campaigns-overview-page/campaigns-overview-page').then(component => component.CampaignsOverviewPage)
            },

            {
                path: 'edit',
                data: {isEditMode: true, breadcrumb: 'Edit', accessRole: [0, 1]},
                loadComponent: () => import('../pages/campaigns-form-page/campaigns-form-page').then(component => component.CampaignsFormPage)
            },

            {
                path: 'delete',
                data: { breadcrumb: 'Delete' },
                loadComponent: () => import('../pages/campaign-delete-page/campaign-delete-page').then(component => component.CampaignDeletePage)
            },
        ]
    }
]