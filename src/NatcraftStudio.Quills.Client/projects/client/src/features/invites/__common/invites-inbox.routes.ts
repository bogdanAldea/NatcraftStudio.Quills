import { Route } from '@angular/router';

export const INVITES_INBOC_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../invite-inbox/invite-inbox').then(component => component.InviteInbox)
    }
]