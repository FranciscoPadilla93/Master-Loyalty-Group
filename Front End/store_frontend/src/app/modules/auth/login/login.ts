import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class Login {
  email = '';
  password = '';
  message = '';
  errorMessage: string = '';

  constructor(private authService: AuthService, private router: Router) {}

  onLogin(): void {
    this.errorMessage = ''; // limpia el mensaje anterior

    this.authService.login(this.email, this.password).subscribe({
      next: (response) => {
        if (response.success) {
          localStorage.setItem('cliente', JSON.stringify(response.cliente));
          this.router.navigate(['/tienda']);
        } else {
          this.errorMessage = response.message || 'Credenciales incorrectas.';
        }
      },
      error: (err) => {
        if (err.status === 401) {
          this.errorMessage = 'Correo o contraseña incorrectos.';
        } else if (err.status === 0) {
          this.errorMessage = 'No se pudo conectar al servidor.';
        } else {
          this.errorMessage = 'Ocurrió un error inesperado.';
        }
        console.error('Error en login:', err);
      }
    });
  }
}
