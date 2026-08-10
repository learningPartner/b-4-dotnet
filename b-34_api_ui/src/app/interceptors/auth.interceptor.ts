import { HttpInterceptorFn } from '@angular/common/http';

const ACCESS_TOKEN_KEY = 'b34_access_token';

/** Adds the saved JWT to every outgoing API request. */
export const addAccessTokenInterceptor: HttpInterceptorFn = (request, next) => {
  const accessToken = localStorage.getItem(ACCESS_TOKEN_KEY);

  if (!accessToken) {
    return next(request);
  }

  const requestWithToken = request.clone({
    setHeaders: {
      Authorization: `Bearer ${accessToken}`
    }
  });

  return next(requestWithToken);
};
