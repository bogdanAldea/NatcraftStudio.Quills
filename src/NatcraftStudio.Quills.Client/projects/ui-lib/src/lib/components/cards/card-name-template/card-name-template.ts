import { Component, Input } from '@angular/core';

@Component({
  selector: 'natlib-card-name-template',
  imports: [],
  templateUrl: './card-name-template.html',
  styleUrl: './card-name-template.scss',
})
export class CardNameTemplate {
  @Input()
  public value: string = "";
}
