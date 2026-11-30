import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-no-encontrado',
  standalone: true,
  imports: [RouterLink],
  template: `
    <h2>Página no encontrada</h2>
    <p>La ruta introducida no existe.</p>
    <a routerLink="/inicio">Volver al inicio</a>
  `
})
export class NoEncontradoComponent {}
