import { Routes } from '@angular/router';
import { OperationsComponent } from './operations.component';
import { FiltersComponent } from './filters.component';

export const routes: Routes = [
  { path: '', component: OperationsComponent },
  { path: 'filters', component: FiltersComponent }
];
