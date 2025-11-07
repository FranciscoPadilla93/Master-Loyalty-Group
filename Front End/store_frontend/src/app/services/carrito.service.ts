import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CarritoService {
  private apiUrl = 'https://localhost:7087/api/Carrito';

  constructor(private http: HttpClient) {}

  getCarritoByCliente(idCliente: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/GetByCliente/${idCliente}`);
  }

  agregarArticulo(idCliente: number, idArticulo: number, cantidad: number): Observable<any> {
    const body = { idCliente, idArticulo, cantidad };
    return this.http.post(`${this.apiUrl}/AgregarArticulo`, body);
  }

  eliminarArticulo(idCarrito: number, idArticulo: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/EliminarArticulo/${idCarrito}/${idArticulo}`);
  }

  vaciarCarrito(idCarrito: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/EliminarCarrito/${idCarrito}`);
  }
}
