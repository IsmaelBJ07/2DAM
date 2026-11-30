import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Game } from '../models/game';

@Injectable({ providedIn: 'root' })
export class GameService {
  private readonly url = 'http://localhost:3000/games';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Game[]> {
    return this.http.get<Game[]>(this.url);
  }

  create(game: Game): Observable<Game> {
    return this.http.post<Game>(this.url, game);
  }

  update(game: Game): Observable<Game> {
    return this.http.put<Game>(`${this.url}/${game.id}`, game);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
