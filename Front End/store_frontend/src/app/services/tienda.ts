import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Tienda {
  private apiUrl = 'https://localhost:7087/api/tienda';

  constructor(private http: HttpClient) {}

  getAllStores(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}`);
  }

  getArticulosByTienda(idTienda: number): Observable<any[]> {
    return this.http.get<any[]>(`https://localhost:7087/api/articulo/GetByTienda/${idTienda}`);
  }

  addToCart(idCliente: number, idArticulo: number, cantidad: number): Observable<any> {
    return this.http.post(`https://localhost:7087/api/carrito/AddArticulo`, {
      idCliente,
      idArticulo,
      cantidad
    });
  }
}
