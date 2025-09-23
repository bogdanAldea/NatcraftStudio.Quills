import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideAuth0 } from '@auth0/auth0-angular';
import { environment } from '../environments/environment';

import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { spinnerInterceptor } from '@shared/natcraft-ui';
import { credentialsInterceptor, IDENTITY_API_BASE_URL, IdentityApiClient, QUILLS_API_BASE_URL, QuillsApiClient } from '@shared/natcraft-auth';

export const appConfig: ApplicationConfig = {
  providers: [
    provideHttpClient(withInterceptors([spinnerInterceptor, credentialsInterceptor])),
    provideBrowserGlobalErrorListeners(),
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideAuth0({
      domain: environment.authentication.provider.domain,
      clientId: environment.authentication.provider.clientId,
      authorizationParams: {
        audience: environment.authentication.params.audience,
        scope: environment.authentication.params.scope,
        redirect_uri: environment.authentication.params.redirectUri
      }
    }),
    {
      provide: IDENTITY_API_BASE_URL,
      useValue: environment.apiUrl
    },
    IdentityApiClient,

    {
      provide: QUILLS_API_BASE_URL,
      useValue: environment.apiUrl
    },
    QuillsApiClient
  ]
};
