import { Route } from "@angular/router";

export const USER_INVITES_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/invites-received-page/invites-received-page').then(component => component.InvitesReceivedPage)
    }
]

export const CAMPAIGN_INVITES_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/invites-shell-page/invites-shell-page').then(component => component.InvitesShellPage),
        children: [
            {
                path: '',
                data: { breadcrumb: 'Sent', accessRole: [0] },
                loadComponent: () => import('../pages/invites-sent-page/invites-sent-page').then(component => component.InvitesSentPage)
            },

                {
                path: 'new',
                data: { breadcrumb: 'New', accessRole: [0] },
                loadComponent: () => import('../pages/invites-form-page/invites-form-page').then(component => component.InvitesFormPage)
            }
        ]
    },
]