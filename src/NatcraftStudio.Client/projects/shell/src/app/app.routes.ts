import { Routes } from '@angular/router';
import { loadRemoteModule, LoadRemoteModuleOptions } from '@angular-architects/module-federation';
import { authenticationGuard } from '@shared/natcraft-auth';
import { SystemAppIds, SystemApps } from '@shared/natcraft-util';

export const routes: Routes = [
  {
  path: '',
  redirectTo: 'quills',
  pathMatch: 'full'
},
  {
    path: 'quills',
    data: { systemApp: SystemApps.Quills, systemAppId: SystemAppIds.QuillsId },
    canActivate: [authenticationGuard],
    loadComponent: () =>
      loadRemoteModule({
        type: 'module',
        remoteEntry: 'http://localhost:4201/remoteEntry.js',
        exposedModule: './Component',             
      }).then(m => m.App),
    loadChildren: () =>
      loadRemoteModule({
        type: 'module',
        remoteEntry: 'http://localhost:4201/remoteEntry.js',
        exposedModule: './Component',
      }).then(m => m.routes),
  },

  {
    path: 'anvils',
    data: { systemApp: SystemApps.Anvils, systemAppId: SystemAppIds.AnvilsId },
    loadComponent: () => import('../../../anvils/src/app/app').then(page => page.App),
    loadChildren: () =>
      loadRemoteModule({
        type: 'module',
        remoteEntry: 'http://localhost:4202/remoteEntry.js',
        exposedModule: './Component',
      }).then(m => m.routes),
  },

  {
    path: 'codex',
    data: { systemApp: SystemApps.Codex, systemAppId: SystemAppIds.CodexId },
    loadComponent: () => import('../../../codex/src/app/app').then(page => page.App),
    loadChildren: () =>
      loadRemoteModule({
        type: 'module',
        remoteEntry: 'http://localhost:4203/remoteEntry.js',
        exposedModule: './Component',
      }).then(m => m.routes),
  },
];
