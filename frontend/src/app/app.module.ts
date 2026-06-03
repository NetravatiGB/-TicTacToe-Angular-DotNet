import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

import { AppComponent } from './app.component';
import { GameBoardComponent } from './components/game-board/game-board.component';
import { ScoreboardComponent } from './components/scoreboard/scoreboard.component';
import { MoveHistoryComponent } from './components/move-history/move-history.component';

@NgModule({
  declarations: [
    AppComponent,
    GameBoardComponent,
    ScoreboardComponent,
    MoveHistoryComponent
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    FormsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
