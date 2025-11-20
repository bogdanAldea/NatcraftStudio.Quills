import { Environment } from "./environment.interface";

export const environment: Environment = {
  production: false,
  staging: true,
  apiUrl: "https://quills-staging-api-a6d5ewcedgegb9d9.westeurope-01.azurewebsites.net",
  authentication: {
    provider: {
      domain: "dev-6vdsi6xamzj1mpb8.us.auth0.com",
      clientId: "jdaLI1lJMdvMH8G5DOEJIllEydT7z9oD",
    },

    params: {
      audience: "https://quills-staging-api-a6d5ewcedgegb9d9.westeurope-01.azurewebsites.net",
      scope:"openid profile email",
      redirectUri: window.location.origin
    }
  }
};
