
import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { JobApplicationForm } from './components/job-application-form/job-application-form';
import { Applications } from './components/applications/applications';
import { ApplicationDetails } from './components/application-details/application-details';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: 'apply', component: JobApplicationForm },
  { path: 'applications', component: Applications },
  { path: 'applications/:id', component: ApplicationDetails },
  { path: '**', redirectTo: 'home' }
];
