import { inject, PLATFORM_ID } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../Services/auth-service';
import { isPlatformBrowser } from '@angular/common';

export const roleGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const platformId = inject(PLATFORM_ID);

  if (isPlatformBrowser(platformId)) {
    const expectedRoles = route.data['roles'] as Array<string>;
    const userRoles = authService.getRoles();

    const hasAccess = authService.isLoggedIn() && 
                      userRoles.some(role => expectedRoles.includes(role));

    if (hasAccess) {
      return true;
    }

    alert("Access Denied: You do not have permission to view this page.");
    router.navigate(['/login']);
    return false;
  }

  return true;
};