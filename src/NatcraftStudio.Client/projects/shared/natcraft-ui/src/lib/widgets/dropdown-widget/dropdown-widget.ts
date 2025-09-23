import { Component, Input } from '@angular/core';
import { DropdownField, LinkTypeTemplateDirective } from '@shared/natcraft-ui';

@Component({
  selector: 'lib-dropdown-widget',
  imports: [DropdownField],
  templateUrl: './dropdown-widget.html',
  styleUrl: './dropdown-widget.scss'
})
export class DropdownWidget<T> {
  @Input() items: T[] = [];
}
