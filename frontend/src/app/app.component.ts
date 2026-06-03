import { Component, OnInit } from '@angular/core';
import { GameService } from './services/game.service';
import { GameResponse, Scoreboard } from './models/game.model';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  game: GameResponse | null = null;
  scoreboard: Scoreboard = { xWins: 0, oWins: 0, draws: 0 };
  selectedMode: number = 0; // 0 = TwoPlayer, 1 = Computer
  errorMessage: string | null = null;

  constructor(private gameService: GameService) {}

  ngOnInit(): void {
    this.startNewGame();
  }

  startNewGame(): void {
    this.errorMessage = null;
    this.gameService.createGame(this.selectedMode).subscribe({
      next: (game) => {
        this.game = game;
        this.scoreboard = game.scoreboard;
      },
      error: () => {
        this.errorMessage = 'Failed to create game. Is the backend running?';
      }
    });
  }

  onCellClick(event: { row: number; col: number }): void {
    if (!this.game || this.game.status !== 'InProgress') return;

    const player = this.game.currentPlayer === 'X' ? 0 : 1;
    this.gameService.makeMove(this.game.id, player, event.row, event.col).subscribe({
      next: (game) => {
        this.game = game;
        this.scoreboard = game.scoreboard;
        this.errorMessage = null;
      },
      error: (err) => {
        this.errorMessage = err.error?.error || 'Invalid move';
      }
    });
  }

  undoMove(): void {
    if (!this.game) return;
    this.gameService.undoMove(this.game.id).subscribe({
      next: (game) => {
        this.game = game;
        this.scoreboard = game.scoreboard;
        this.errorMessage = null;
      },
      error: (err) => {
        this.errorMessage = err.error?.error || 'Cannot undo';
      }
    });
  }

  resetGame(): void {
    if (!this.game) return;
    this.gameService.resetGame(this.game.id).subscribe({
      next: (game) => {
        this.game = game;
        this.scoreboard = game.scoreboard;
        this.errorMessage = null;
      },
      error: () => {
        this.errorMessage = 'Failed to reset game';
      }
    });
  }

  resetScoreboard(): void {
    this.gameService.resetScoreboard().subscribe({
      next: (scoreboard) => {
        this.scoreboard = scoreboard;
        this.errorMessage = null;
      },
      error: () => {
        this.errorMessage = 'Failed to reset scoreboard';
      }
    });
  }

  onModeChange(): void {
    this.startNewGame();
  }

  get statusMessage(): string {
    if (!this.game) return '';
    if (this.game.status === 'Won') return `Player ${this.game.winner} Wins!`;
    if (this.game.status === 'Draw') return "It's a Draw!";
    return `Current Turn: Player ${this.game.currentPlayer}`;
  }

  get isGameOver(): boolean {
    return this.game?.status !== 'InProgress';
  }

  get canUndo(): boolean {
    return !!this.game && this.game.moveHistory.length > 0;
  }
}
