import { Routes } from '@angular/router';
import { AdminComponent } from './Components/admin-component/admin-component';
import { roleGuard } from './Guard/role-guard-guard';
import { HrComponent } from './Components/hr-component/hr-component';
import { WelcomeComponent } from './Components/welcome-component/welcome-component';
import { Login } from './Components/login/login';


export const routes: Routes = [
  { 
    path: 'admin-dashboard', 
    component: AdminComponent, 
    canActivate: [roleGuard], 
    data: { roles: ['Admin'] } 
  },
  { 
    path: 'hr-portal', 
    component: HrComponent, 
    canActivate: [roleGuard], 
    data: { roles: ['HR'] } 
  },
  { path: 'welcome', component: WelcomeComponent },
  { path: 'login', component: Login },
  { path: '', redirectTo: '/login', pathMatch: 'full' }

];
