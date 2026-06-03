export interface GameResponse {
  id: string;
  board: (string | null)[][];
  currentPlayer: string;
  mode: string;
  status: string;
  winner: string | null;
  winningCells: number[][] | null;
  moveHistory: MoveResponse[];
  scoreboard: Scoreboard;
}

export interface MoveResponse {
  moveNumber: number;
  player: string;
  position: string;
}

export interface Scoreboard {
  xWins: number;
  oWins: number;
  draws: number;
}

export interface CreateGameRequest {
  mode: number;
}

export interface MoveRequest {
  player: number;
  row: number;
  column: number;
}
