import { Component, Input } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'natlib-dropdown-widget',
  imports: [
    MatSelectModule, 
    MatInputModule, 
  ],
  templateUrl: './dropdown-widget.html',
  styleUrl: './dropdown-widget.scss',
})
export class DropdownWidget<T> {
  @Input() items: T[] = [];
  control = new FormControl('');
}
