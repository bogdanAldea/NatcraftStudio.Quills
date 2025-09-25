export interface Environment {
    production: boolean;
    staging: boolean;
    apiUrl: string;
    authentication: Authentication
    imageEndpointUrl: string;
}

export interface Authentication {
  provider: AuthenticationProvider;
  params: AuthorizationParams;
}

export interface AuthenticationProvider {
  domain: string;
  clientId: string;
}

export interface AuthorizationParams {
  audience: string;
  scope: string;
  redirectUri: string;
}
