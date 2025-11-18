import { FormControl } from "@angular/forms";
import { MatChipInputEvent } from "@angular/material/chips";

export class ChipHelper {
    private readonly control: FormControl;
    readonly items: string[];

    constructor(control: FormControl, items: string[]) {
        this.control = control;
        this.items = control.value ?? items;
    }

    addChipItem(event: MatChipInputEvent): void {
        const value = (event.value || '').trim();

        if (value) {
            this.items.push(value);
            this.control.patchValue(this.items)
        }

        event.chipInput.clear();
    }

    removeChipItem(item: string): void {
        const index = this.items.indexOf(item);

        if (index < 0) {
            return;
        }

        this.items.splice(index, 1);
    }
}