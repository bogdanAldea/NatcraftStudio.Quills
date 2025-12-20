import { Component, Input } from '@angular/core';

@Component({
  selector: 'natlib-card-tags-template',
  imports: [],
  templateUrl: './card-tags-template.html',
  styleUrl: './card-tags-template.scss',
})
export class CardTagsTemplate {
  @Input()
  public value: string = "";
}
