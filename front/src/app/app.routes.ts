import { Routes } from '@angular/router';
import { MantenimientoPezListComponent } from './pages/mantenimiento/mantenimiento-pez-list/mantenimiento-categoríapez.component';
import { MantenimientoPezEditarComponent } from './pages/mantenimiento/mantenimiento-pez-editar/mantenimiento-pez-editar.component';

export const routes: Routes = [
  {
    path: '',
    component: MantenimientoPezListComponent,
  },
  {
    path: 'mantenimiento/nuevo',
    component: MantenimientoPezEditarComponent,
  },
  {
    path: 'mantenimiento/editar/:id',
    component: MantenimientoPezEditarComponent,
  },
  {
    path: '**',
    redirectTo: '',
    pathMatch: 'full',
  },
];
