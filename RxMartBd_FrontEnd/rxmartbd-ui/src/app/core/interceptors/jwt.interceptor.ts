import { HttpInterceptorFn } from '@angular/common/http';

export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  // 1. Grab the token from Local Storage
  const token = localStorage.getItem('rxmart_token');

  // 2. If the token exists, attach it to the headers
  if (token) {
    const clonedRequest = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
    // Send the modified request to the .NET API
    return next(clonedRequest);
  }

  // 3. If there is no token (e.g., user is not logged in), just send the normal request
  return next(req);
};