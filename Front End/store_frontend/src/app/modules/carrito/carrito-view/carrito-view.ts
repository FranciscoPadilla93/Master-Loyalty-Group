// import { Component, OnInit } from '@angular/core';
// import { CarritoService } from '../../../services/carrito.service';
// import { CommonModule } from '@angular/common';


// @Component({
//   selector: 'app-carrito-view',
//   templateUrl: './carrito-view.html',
//   imports: [CommonModule],
//   styleUrls: ['./carrito-view.css']
// })
// export class CarritoView implements OnInit {
//   carrito: any;
//   idCliente = 1; // Por ahora fijo, luego puedes tomarlo del login

//   constructor(private carritoService: CarritoService) {}

//   ngOnInit(): void {
//     this.obtenerCarrito();
//   }

//   obtenerCarrito(): void {
//     this.carritoService.getCarritoByCliente(this.idCliente).subscribe({
//       next: (res) => this.carrito = res,
//       error: (err) => console.error('Error al obtener carrito:', err)
//     });
//   }

//   eliminarArticulo(idCarrito: number, idArticulo: number): void {
//     this.carritoService.eliminarArticulo(idCarrito, idArticulo).subscribe({
//       next: (res) => {
//         alert(res?.message ?? 'Artículo eliminado');
//         this.obtenerCarrito();
//       },
//       error: (err) => console.error('Error al eliminar artículo:', err)
//     });
//   }

//   vaciarCarrito(idCarrito: number): void {
//     this.carritoService.vaciarCarrito(idCarrito).subscribe({
//       next: (res) => {
//         alert(res?.message ?? 'Carrito eliminado');
//         this.obtenerCarrito();
//       },
//       error: (err) => console.error('Error al vaciar carrito:', err)
//     });
//   }
// }

import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { CarritoService } from '../../../services/carrito.service';

@Component({
  selector: 'app-carrito-view',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './carrito-view.html',
  styleUrls: ['./carrito-view.css']
})
export class CarritoView implements OnInit {
  carrito: any = null;
  idCliente = 0;

  constructor(private carritoService: CarritoService) {}

  ngOnInit(): void {
    const storedId = localStorage.getItem('ultimoCarritoCliente');
    this.idCliente = storedId ? Number(storedId) : 1;
    this.obtenerCarrito();
  }

  obtenerCarrito(): void {
    this.carritoService.getCarritoByCliente(this.idCliente).subscribe({
      next: (res) => this.carrito = res,
      error: (err) => console.error('Error al obtener carrito:', err)
    });
  }

  eliminarArticulo(idCarrito: number, idArticulo: number): void {
    this.carritoService.eliminarArticulo(idCarrito, idArticulo).subscribe({
      next: (res) => {
        alert(res?.message ?? 'Artículo eliminado');
        this.obtenerCarrito();
      },
      error: (err) => console.error('Error al eliminar artículo:', err)
    });
  }

  vaciarCarrito(idCarrito: number): void {
    this.carritoService.vaciarCarrito(idCarrito).subscribe({
      next: (res) => {
        alert(res?.message ?? 'Carrito vaciado');
        this.obtenerCarrito();
      },
      error: (err) => console.error('Error al vaciar carrito:', err)
    });
  }
}

