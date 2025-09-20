import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideAuth0 } from '@auth0/auth0-angular';
import { environment } from '../environments/environment';

import { API_BASE_URL, credentialsInterceptor, IdentityApiClient } from '@shared/natcraft-auth';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { spinnerInterceptor } from '@shared/natcraft-ui';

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
      provide: API_BASE_URL,
      useValue: environment.apiUrl
    },
    IdentityApiClient,
    // IdentityApiClient,
    // HttpClient,
    // {
    //   provide: IDENTITY_PROXY_TOKEN,
    //   useClass: IdentityProxy
    // },
  ]
};
