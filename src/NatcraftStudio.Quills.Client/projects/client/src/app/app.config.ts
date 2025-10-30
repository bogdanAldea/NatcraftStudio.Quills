import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZonelessChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideHttpClient } from '@angular/common/http';
import { provideAuth0 } from '@auth0/auth0-angular';
import { environment } from '../environments/environment.development';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZonelessChangeDetection(),
    provideRouter(routes),
    provideHttpClient(),
    provideAuth0({
      domain: environment.authentication.provider.domain,
      clientId: environment.authentication.provider.clientId,
      authorizationParams: {
        audience: environment.authentication.params.audience,
        scope: environment.authentication.params.scope,
        redirect_uri: environment.authentication.params.redirectUri
      }
    })
  ]
};
