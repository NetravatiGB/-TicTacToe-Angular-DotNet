import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-game-board',
  templateUrl: './game-board.component.html',
  styleUrls: ['./game-board.component.scss']
})
export class GameBoardComponent {
  @Input() board: (string | null)[][] = [];
  @Input() winningCells: number[][] | null = null;
  @Input() gameOver = false;
  @Output() cellClick = new EventEmitter<{ row: number; col: number }>();

  onCellClick(row: number, col: number): void {
    if (!this.gameOver && !this.board[row][col]) {
      this.cellClick.emit({ row, col });
    }
  }

  isWinningCell(row: number, col: number): boolean {
    if (!this.winningCells) return false;
    return this.winningCells.some(cell => cell[0] === row && cell[1] === col);
  }

  getCellClass(row: number, col: number): string {
    const classes: string[] = [];
    const value = this.board[row]?.[col];
    if (value) classes.push(`cell-${value.toLowerCase()}`);
    if (this.isWinningCell(row, col)) classes.push('winning-cell');
    if (!value && !this.gameOver) classes.push('cell-empty');
    return classes.join(' ');
  }
}
