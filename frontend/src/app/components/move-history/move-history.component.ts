import { Component, Input } from '@angular/core';
import { MoveResponse } from '../../models/game.model';

@Component({
  selector: 'app-move-history',
  templateUrl: './move-history.component.html',
  styleUrls: ['./move-history.component.scss']
})
export class MoveHistoryComponent {
  @Input() moves: MoveResponse[] = [];
}
