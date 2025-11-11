import { Component, Injectable, Input } from '@angular/core';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { BehaviorSubject, Observable } from 'rxjs';
import { WidgetServiceBus } from '../widgets.service';

@Component({
  selector: 'natlib-dropdown-widget',
  imports: [
    MatSelectModule, 
    MatInputModule,
    FormsModule,
    ReactiveFormsModule
  ],
  templateUrl: './dropdown-widget.html',
  styleUrl: './dropdown-widget.scss',
})
export class DropdownWidget {
  @Input()
  channelId = 'testId'

  @Input() items: DropdownItem[] = [];
  control!: FormControl<DropdownItem>;

  constructor(private bus: WidgetServiceBus<DropdownItem>) {}

  ngOnInit() {
    const initial = this.items[0];
    console.log(this.items)
    this.control = new FormControl(initial, { nonNullable: true })
    this.bus.select(this.channelId, initial);

    this.control?.valueChanges.subscribe(v => this.bus.select(this.channelId, v));
  }
}

export interface DropdownItem {
  id: string;
  value: string
}