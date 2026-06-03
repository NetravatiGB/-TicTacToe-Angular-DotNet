import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GameResponse, CreateGameRequest, MoveRequest, Scoreboard } from '../models/game.model';

@Injectable({
  providedIn: 'root'
})
export class GameService {
  private baseUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) {}

  createGame(mode: number): Observable<GameResponse> {
    return this.http.post<GameResponse>(`${this.baseUrl}/games`, { mode });
  }

  getGame(id: string): Observable<GameResponse> {
    return this.http.get<GameResponse>(`${this.baseUrl}/games/${id}`);
  }

  makeMove(id: string, player: number, row: number, column: number): Observable<GameResponse> {
    return this.http.post<GameResponse>(`${this.baseUrl}/games/${id}/moves`, { player, row, column });
  }

  undoMove(id: string): Observable<GameResponse> {
    return this.http.post<GameResponse>(`${this.baseUrl}/games/${id}/undo`, {});
  }

  resetGame(id: string): Observable<GameResponse> {
    return this.http.post<GameResponse>(`${this.baseUrl}/games/${id}/reset`, {});
  }

  getScoreboard(): Observable<Scoreboard> {
    return this.http.get<Scoreboard>(`${this.baseUrl}/scoreboard`);
  }

  resetScoreboard(): Observable<Scoreboard> {
    return this.http.post<Scoreboard>(`${this.baseUrl}/scoreboard/reset`, {});
  }
}
