import { Component, Input } from '@angular/core';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'natlib-card-activity-template',
  imports: [
    MatChipsModule,
  ],
  templateUrl: './card-activity-template.html',
  styleUrl: './card-activity-template.scss',
})
export class CardActivityTemplate {
  @Input()
  public value: string = "";
}
