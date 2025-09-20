import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'lib-dropdown-option',
  standalone: true,
  templateUrl: './dropdown-option.html',
  styleUrls: ['./dropdown-option.scss'],
  imports: [CommonModule]
})
export class DropdownOption<TValue> {
  @Input() value!: TValue;
  @Input() selected: boolean = false;
}
