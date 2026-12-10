import { HttpInterceptorFn } from '@angular/common/http';
import { crossSiteClientHeader, isApiUrl } from './environment';

/**
 * Sends cookies on API calls (required for the HttpOnly refresh cookie when the SPA is hosted
 * cross-origin, e.g. Vercel -> Render) and marks them with the custom header the API requires
 * as CSRF protection in cross-site mode. Same-origin (Docker Compose) behavior is unchanged.
 * Non-API requests are left untouched.
 */
export const credentialsInterceptor: HttpInterceptorFn = (request, next) => {
  if (!isApiUrl(request.url)) {
    return next(request);
  }

  return next(
    request.clone({
      withCredentials: true,
      setHeaders: { [crossSiteClientHeader.name]: crossSiteClientHeader.value },
    }),
  );
};
