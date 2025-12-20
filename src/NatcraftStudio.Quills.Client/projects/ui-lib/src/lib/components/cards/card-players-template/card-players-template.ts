import { Component, Input } from '@angular/core';

@Component({
  selector: 'natlib-card-players-template',
  imports: [],
  templateUrl: './card-players-template.html',
  styleUrl: './card-players-template.scss',
})
export class CardPlayersTemplate {
  @Input()
  public value: string[] = [];
}
