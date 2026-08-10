import { Routes } from '@angular/router';
import { LoginComponent } from './login.component';
import { ProductMasterComponent } from './product-master.component';
import { authGuard } from './services/auth.service';
import { BulkUploadComponent } from './bulk-upload.component';
import { CategoryMasterComponent } from './category-master.component';
import { CustomerComponent } from './customer.component';
import { EcommerceComponent } from './ecommerce.component';
import { EmployeeMasterComponent } from './employee-master.component';
import { EmployeeOnboardingComponent } from './employee-onboarding.component';
import { ProductDemoComponent } from './product-demo.component';
import { TeacherComponent } from './teacher.component';
import { UserComponent } from './user.component';
import { WeatherComponent } from './weather.component';

export const routes: Routes = [
	{ path: '', redirectTo: 'products', pathMatch: 'full' },
	{ path: 'login', component: LoginComponent },
	{ path: 'products', component: ProductMasterComponent, canActivate: [authGuard] },
	{ path: 'quick-products', component: ProductDemoComponent, canActivate: [authGuard] },
	{ path: 'categories', component: CategoryMasterComponent, canActivate: [authGuard] },
	{ path: 'bulk-upload', component: BulkUploadComponent, canActivate: [authGuard] },
	{ path: 'customers', component: CustomerComponent, canActivate: [authGuard] },
	{ path: 'employee-onboarding', component: EmployeeOnboardingComponent, canActivate: [authGuard] },
	{ path: 'employees', component: EmployeeMasterComponent, canActivate: [authGuard] },
	{ path: 'teachers', component: TeacherComponent, canActivate: [authGuard] },
	{ path: 'ecommerce', component: EcommerceComponent, canActivate: [authGuard] },
	{ path: 'users', component: UserComponent, canActivate: [authGuard] },
	{ path: 'weather', component: WeatherComponent, canActivate: [authGuard] },
	{ path: '**', redirectTo: 'products' }
];
