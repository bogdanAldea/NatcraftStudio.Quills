import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { WidgetServiceBus } from '../widgets.service';

@Component({
  selector: 'natlib-dropdown-widget',
  imports: [MatSelectModule, MatInputModule, FormsModule, ReactiveFormsModule],
  templateUrl: './dropdown-widget.html',
  styleUrl: './dropdown-widget.scss',
})
export class DropdownWidget implements OnInit, OnChanges {
  @Input() channelId = '';
  @Input() selectedId = '';
  @Input() label = '';
  @Input() items: DropdownItem[] = [];

  control = new FormControl<DropdownItem | null>(null);

  constructor(private bus: WidgetServiceBus<DropdownItem>) {}

  ngOnInit() {
    const selected = this.pickById(this.selectedId) ?? null;
    this.control.setValue(selected, { emitEvent: false });
    
    if (selected) this.bus.select(this.channelId, selected);

    this.control.valueChanges.subscribe(v => {
      if (v) this.bus.select(this.channelId, v);
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['items'] || changes['selectedId']) {
      const desiredId = this.selectedId || this.control.value?.id || '';
      const updated = this.pickById(desiredId) ?? null;

      const needsUpdate =
        !this.control.value ||
        this.control.value.id !== updated?.id ||
        (updated && this.control.value.value !== updated.value);

      if (needsUpdate) {
        this.control.setValue(updated, { emitEvent: false });
        if (updated) this.bus.select(this.channelId, updated);
      }
    }
  }

  compareById = (a: DropdownItem | null, b: DropdownItem | null) =>
    !!a && !!b ? a.id === b.id : a === b;

  trackById = (_: number, it: DropdownItem) => it.id;

  private pickById(id: string): DropdownItem | undefined {
    if (!id) return undefined;
    return this.items.find(i => i.id === id);
  }
}

export interface DropdownItem {
  id: string;
  value: string;
}
