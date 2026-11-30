import { Component, OnInit } from '@angular/core';
import {
  FormControl,
  FormGroup,
  FormGroupDirective,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Game } from './models/game';
import { GameService } from './services/game.service';

@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  games: Game[] = [];
  editingId: number | null = null;
  message = '';

  gameForm = new FormGroup({
    title: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(3)]
    }),
    genre: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required]
    }),
    platform: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required]
    }),
    price: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0.01)]
    }),
    stock: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0), Validators.pattern(/^\d+$/)]
    })
  });

  constructor(private gameService: GameService) {}

  ngOnInit(): void {
    this.loadGames();
  }

  guardar(form: FormGroupDirective): void {
    this.gameForm.markAllAsTouched();
    if (this.gameForm.invalid) {
      return;
    }

    const values = this.gameForm.getRawValue();
    const game: Game = this.editingId === null
      ? values
      : { ...values, id: this.editingId };

    const request = this.editingId === null
      ? this.gameService.create(game)
      : this.gameService.update(game);

    request.subscribe({
      next: () => {
        this.message = this.editingId === null
          ? 'Videojuego creado.'
          : 'Videojuego actualizado.';
        this.loadGames();
        form.resetForm();
        this.editingId = null;
      },
      error: () => {
        this.message = 'No se pudo guardar. Comprueba que JSON Server esté activo.';
      }
    });
  }

  editar(game: Game): void {
    this.editingId = game.id ?? null;
    this.gameForm.patchValue(game);
  }

  eliminar(game: Game): void {
    if (game.id === undefined) {
      return;
    }

    this.gameService.delete(game.id).subscribe({
      next: () => {
        this.message = 'Videojuego eliminado.';
        this.loadGames();
      },
      error: () => {
        this.message = 'No se pudo eliminar el videojuego.';
      }
    });
  }

  limpiar(form: FormGroupDirective): void {
    this.editingId = null;
    this.message = '';
    form.resetForm();
  }

  private loadGames(): void {
    this.gameService.getAll().subscribe({
      next: games => this.games = games,
      error: () => this.message = 'No se pudo cargar la lista. Ejecuta JSON Server.'
    });
  }
}
