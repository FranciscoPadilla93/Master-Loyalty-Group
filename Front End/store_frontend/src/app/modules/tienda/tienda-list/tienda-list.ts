// import { Component, OnInit } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { FormsModule } from '@angular/forms';
// import { Tienda } from '../../../services/tienda';      
// import { Carrito } from '../../carrito/carrito';    
// import { Router } from '@angular/router';

// @Component({
//   selector: 'app-tienda-list',
//   standalone: true,
//   imports: [CommonModule, FormsModule],
//   templateUrl: './tienda-list.html',
//   styleUrls: ['./tienda-list.css']
// })
// export class TiendaList implements OnInit {
//   tiendas: any[] = [];
//   articulos: any[] = [];
//   idCliente = 1; 

//   constructor(private tiendaService: Tienda, private carritoService: Carrito, private router: Router) {}

//   ngOnInit(): void {
//     this.obtenerTiendas();
//   }

//   obtenerTiendas(): void {
//     this.tiendaService.getAllStores().subscribe({
//       next: (data) => this.tiendas = data,
//       error: (err) => console.error('Error al obtener tiendas:', err)
//     });
//   }

//   verArticulos(idTienda: number): void {
//     this.tiendaService.getArticulosByTienda(idTienda).subscribe({
//       next: (data) => this.articulos = data,
//       error: (err) => console.error('Error al obtener artículos:', err)
//     });
//   }

//   agregarAlCarrito(idArticulo: number): void {
//     const cantidad = 1;
//     this.carritoService.agregarArticulo(this.idCliente, idArticulo, cantidad).subscribe({
//       next: (res) => {
//         console.log('✅ Artículo agregado correctamente:', res);
//         alert(res?.message ?? 'Artículo agregado al carrito');
//       },
//       error: (err) => {
//         console.error('❌ Error al agregar artículo:', err);
//         alert('Error al agregar al carrito');
//       }
//     });
//   }
// }
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Tienda } from '../../../services/tienda';  
import { CarritoService } from '../../../services/carrito.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-tienda-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tienda-list.html',
  styleUrls: ['./tienda-list.css']
})
export class TiendaList implements OnInit {
  tiendas: any[] = [];
  articulos: any[] = [];
  idCliente = 1;

  constructor(
    private tiendaService: Tienda,
    private carritoService: CarritoService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.getTiendas();
  }

  getTiendas(): void {
    this.tiendaService.getAllStores().subscribe({
      next: (res) => this.tiendas = res,
      error: (err) => console.error('Error al obtener tiendas:', err)
    });
  }

  verArticulos(idTienda: number): void {
    this.tiendaService.getArticulosByTienda(idTienda).subscribe({
      next: (res) => this.articulos = res,
      error: (err) => console.error('Error al obtener artículos:', err)
    });
  }

  agregarAlCarrito(idArticulo: number): void {
    const cantidad = 1;
    this.carritoService.agregarArticulo(this.idCliente, idArticulo, cantidad).subscribe({
      next: (res) => {
        alert(res.message ?? 'Artículo agregado al carrito');
        // Guarda estado del carrito y redirige
        localStorage.setItem('ultimoCarritoCliente', this.idCliente.toString());
        this.router.navigate(['/carrito']);
      },
      error: (err) => {
        console.error('Error al agregar artículo:', err);
        alert('Error al agregar artículo');
      }
    });
  }
}
