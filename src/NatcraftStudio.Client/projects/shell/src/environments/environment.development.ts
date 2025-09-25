import { Environment } from "./environment.interface";

export const environment: Environment = {
  production: false,
  staging: true,
  apiUrl: "https://localhost:7106",
  authentication: {
    provider: {
      domain: "dev-6vdsi6xamzj1mpb8.us.auth0.com",
      clientId: "jdaLI1lJMdvMH8G5DOEJIllEydT7z9oD",
    },

    params: {
      audience: "https://localhost:7106",
      scope:"openid profile email",
      redirectUri: window.location.origin
    }
  },

  imageEndpointUrl: "https://localhost:7106"
};
