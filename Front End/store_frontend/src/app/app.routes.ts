import { Routes } from '@angular/router';
import { Login } from './modules/auth/login/login';
import { TiendaList } from './modules/tienda/tienda-list/tienda-list';
import { CarritoView } from './modules/carrito/carrito-view/carrito-view';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'tienda', component: TiendaList, canActivate: [authGuard] },
  { path: 'carrito', component: CarritoView, canActivate: [authGuard] },
  { path: '', redirectTo: 'login', pathMatch: 'full' }
];
