import { Route } from '@angular/router';

export const INVITES_OUTBOX__ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../invite-shell/invite-shell').then(component => component.InviteShell),
        children: [
            {
                path: '',
                data: { breadcrumb: 'Sent', accessRole: [0] },
                loadComponent: () => import('../invite-outbox/invite-outbox').then(component => component.InviteOutbox)
            },

                {
                path: 'new',
                data: { breadcrumb: 'New', accessRole: [0] },
                loadComponent: () => import('../invite-composer/invite-composer').then(component => component.InviteComposer)
            }
        ]
    },
]