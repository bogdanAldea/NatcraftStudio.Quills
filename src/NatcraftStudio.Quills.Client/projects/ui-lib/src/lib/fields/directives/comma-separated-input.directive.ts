import { Directive, ElementRef, HostListener } from "@angular/core";
import { NgControl } from "@angular/forms";

@Directive({
  selector: 'input[commaSpace], textarea[commaSpace]',
  standalone: true,
})
export class CommaSeparatedInputDirective {
    constructor(
        private el: ElementRef<HTMLInputElement | HTMLTextAreaElement>,
        private ngControl: NgControl) {}

    @HostListener('input', ['$event'])
    onInput(ev: Event): void {
        const el = this.el.nativeElement;
        const ctrl = this.ngControl.control;
        if (!ctrl) return;

        const oldValue = el.value;
        const caret = el.selectionStart ?? oldValue.length;

        // enforce exactly one space after every comma
        const normalized = oldValue.replace(/,(\s)*/g, ', ');

        if (normalized === oldValue) return;

        // recompute caret using the text before the caret only
        const before = oldValue.slice(0, caret);
        const beforeNorm = before.replace(/,(\s)*/g, ', ');
        const newCaret = beforeNorm.length;

        // update input + control (don’t re-emit input)
        el.value = normalized;
        el.setSelectionRange(newCaret, newCaret);
        ctrl.setValue(normalized, { emitEvent: false });
        ctrl.markAsDirty();
    }


  @HostListener('keydown', ['$event'])
  onKeydown(ev: Event): void {
    const e = ev as KeyboardEvent; 
    const el = this.el.nativeElement;
    const { selectionStart, value } = el;

    if (selectionStart == null) return;

    if (e.key === ' ' && selectionStart > 0) {
      const prev2 = value.slice(selectionStart - 2, selectionStart);
      if (prev2 === ', ') {
        e.preventDefault();
      }
    }
  }
}