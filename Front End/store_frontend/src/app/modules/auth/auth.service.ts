import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7087/api/auth';

  constructor(private http: HttpClient) {}

  login(email: string, password: string): Observable<any> {
    const body = { email, password };
    return this.http.post(`${this.apiUrl}/login`, body).pipe(
      tap((res: any) => {
        if (res.success) {
          localStorage.setItem('cliente', JSON.stringify(res.cliente));
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('cliente');
  }

  getCliente(): any {
    const cliente = localStorage.getItem('cliente');
    return cliente ? JSON.parse(cliente) : null;
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('cliente');
  }
}
