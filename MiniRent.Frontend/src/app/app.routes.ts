import { Routes } from '@angular/router';
import { LoginComponent } from './auth/login/login.component';
import { RegisterComponent } from './auth/register/register.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { PropertyListComponent } from './properties/property-list/property-list.component';
import { PropertyDetailComponent } from './properties/property-detail/property-detail.component';
import { RentalListComponent } from './rentals/rental-list/rental-list.component';
import { InquiryListComponent } from './inquiries/inquiry-list/inquiry-list.component';
import { authGuard, roleGuard } from './shared/guards/auth.guard';
import { UserManagementComponent } from './admin/user-management/user-management.component';
import { TenantDashboardComponent } from './tenant/tenant-dashboard/tenant-dashboard.component';
import { HomeComponent } from './home/home.component';

export const routes: Routes = [
  { path: '', component: HomeComponent, pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'properties', component: PropertyListComponent },
  { path: 'properties/:id', component: PropertyDetailComponent },
  { 
    path: '', 
    canActivate: [authGuard],
    children: [
      { path: 'dashboard', component: DashboardComponent },
      { 
        path: 'tenant-dashboard', 
        component: TenantDashboardComponent,
        canActivate: [roleGuard],
        data: { expectedRole: 'Tenant' }
      },
      { path: 'rentals', component: RentalListComponent },
      { path: 'inquiries', component: InquiryListComponent },
      { 
        path: 'users', 
        component: UserManagementComponent,
        canActivate: [roleGuard],
        data: { expectedRole: 'Admin' }
      }
    ]
  },
  { path: '**', redirectTo: '' }
];

