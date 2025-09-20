import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'lib-field-template',
  imports: [CommonModule],
  templateUrl: './field-template.html',
  styleUrl: './field-template.scss'
})
export class FieldTemplate {
  @Input() appearance: "border" | "borderless" = "border";
}
