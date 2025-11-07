import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CarritoView } from './carrito-view/carrito-view';

const routes: Routes = [
  { path: '', component: CarritoView }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CarritoRoutingModule { }
