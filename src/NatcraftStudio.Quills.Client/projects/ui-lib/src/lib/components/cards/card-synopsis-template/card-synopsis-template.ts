import { Component, Input } from '@angular/core';

@Component({
  selector: 'natlib-card-synopsis-template',
  imports: [],
  templateUrl: './card-synopsis-template.html',
  styleUrl: './card-synopsis-template.scss',
})
export class CardSynopsisTemplate {
  @Input()
  public value: string = "";
}
