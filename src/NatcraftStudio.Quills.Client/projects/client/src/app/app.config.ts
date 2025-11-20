import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZonelessChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAuth0 } from '@auth0/auth0-angular';
import { environment } from '../environments/environment.development';
import { CampaignApiClient, CAMPAIGN_API_BASE_URL } from '../apis/game/campaigns';
import { authenticationInterceptor } from '../authentication/authentication.interceptor';
import { spinnerInterceptor } from '@nat/ui';
import { LIBRARY_API_BASE_URL, LibraryApiClient } from '../apis/catalog/library';
import { ACCOUNT_API_BASE_URL, AccountApiClient } from '../apis/system/accounts';
import { PLAYER_API_BASE_URL, PlayerApiClient } from '../apis/game/players';
import { RoutingContextService, USER_PROXY } from '@nat/utils';
import { UserProxy } from '../authentication/user.proxy';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZonelessChangeDetection(),
    provideRouter(routes),
    provideHttpClient(withInterceptors([authenticationInterceptor, spinnerInterceptor])),
    provideAuth0({
      domain: environment.authentication.provider.domain,
      clientId: environment.authentication.provider.clientId,
      authorizationParams: {
        audience: environment.authentication.params.audience,
        scope: environment.authentication.params.scope,
        redirect_uri: environment.authentication.params.redirectUri
      },
      cacheLocation: 'localstorage',
    }),
    RoutingContextService,
    CampaignApiClient,
    LibraryApiClient,
    AccountApiClient,
    PlayerApiClient,
    UserProxy,
    { provide: CAMPAIGN_API_BASE_URL, useValue: environment.apiUrl },
    { provide: LIBRARY_API_BASE_URL, useValue: environment.apiUrl },
    { provide: ACCOUNT_API_BASE_URL, useValue: environment.apiUrl },
    { provide: PLAYER_API_BASE_URL, useValue: environment.apiUrl },
    { provide: USER_PROXY, useClass: UserProxy}
  ]
};
