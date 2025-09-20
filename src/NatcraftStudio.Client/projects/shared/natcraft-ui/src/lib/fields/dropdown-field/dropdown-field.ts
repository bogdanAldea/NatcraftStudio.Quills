import {
  Component,
  ElementRef,
  ViewChild,
  HostListener,
  Input,
  ContentChild,
  TemplateRef,
  forwardRef,
  ChangeDetectorRef
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { CdkConnectedOverlay, OverlayModule } from '@angular/cdk/overlay';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { FieldTemplate, InputField } from '../fields.index';
import { DropdownOption } from '../dropdown-option/dropdown-option';

@Component({
  selector: 'lib-dropdown-field',
  standalone: true,
  imports: [CommonModule, OverlayModule, FormsModule, FieldTemplate, InputField, DropdownOption],
  templateUrl: './dropdown-field.html',
  styleUrls: ['./dropdown-field.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => DropdownField),
      multi: true
    }
  ]
})
export class DropdownField<T> implements ControlValueAccessor {
  private readonly _host: ElementRef<HTMLElement>;
  private _disabled = false;

  public searchTerm = '';
  public open = false;
  public selectedItems: T[] = [];
  public triggerWidth: number = 0;

  @Input() items: T[] = [];
  @Input() multiple = false;

  @Input() matcher?: (item: T, term: string) => boolean;

  @Input() displayWith: (item: T) => string = (item: any) => {
    if (item == null) return '';
    if (typeof item === 'object') {
      return Object.values(item)
        .filter(v => v != null)
        .join(' ');
    }
    return String(item);
  };

  @ViewChild('overlayDir') private _overlayDir!: CdkConnectedOverlay;
  @ViewChild('trigger', { read: ElementRef }) private _triggerRef!: ElementRef<HTMLElement>;
  @ContentChild('dropdownItem') itemTemplate!: TemplateRef<any>;

  constructor(host: ElementRef<HTMLElement>, private cdr: ChangeDetectorRef) {
    this._host = host;
  }

  get filteredItems(): T[] {
    const term = this.searchTerm.trim().toLowerCase();
    const match = this.matcher ?? ((i: T, t: string) => this.displayWith(i).toLowerCase().includes(t));
    return !term ? this.items : this.items.filter(i => match(i, term));
  }

  ngAfterViewInit() {
    Promise.resolve().then(() => {
      this.triggerWidth = this._triggerRef?.nativeElement?.offsetWidth || 0;
      this.cdr.detectChanges();
    });
  }

  onSearch(term: string) {
    this.searchTerm = term ?? '';
  }

  toggleDropdown() {
    if (!this._disabled) this.open = !this.open;
  }

  closeDropdown() {
    this.open = false;
  }

  handleOptionClick(item: T) {
    if (this._disabled) return;

    const alreadySelected = this.selectedItems.includes(item);

    if (this.multiple) {
      this.selectedItems = alreadySelected
        ? this.selectedItems.filter(i => i !== item)
        : [...this.selectedItems, item];

      this.onChange([...this.selectedItems]); 
    } else {
      this.selectedItems = [item];
      this.onChange(item); 
      this.closeDropdown();
    }

    this.onTouched();
  }

  isSelected(item: T): boolean {
    return this.selectedItems.includes(item);
  }

  // get triggerWidth(): number {
  //   return this._triggerRef?.nativeElement?.offsetWidth || 0;
  // }

  writeValue(obj: T | T[] | null): void {
    if (this.multiple) {
      this.selectedItems = Array.isArray(obj) ? obj : [];
    } else {
      this.selectedItems = obj != null ? [obj as T] : [];
    }
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this._disabled = isDisabled;
  }

  private onChange: (val: any) => void = () => {};
  private onTouched: () => void = () => {};

  @HostListener('document:keydown.escape')
  onEscape(): void {
    this.closeDropdown();
  }

  @HostListener('document:mousedown', ['$event'])
  onGlobalMouseDown(event: MouseEvent): void {
    const target = event.target as Node;
    const clickedTrigger = this._host.nativeElement.contains(target);
    const clickedOverlay =
      !!this._overlayDir?.overlayRef &&
      this._overlayDir.overlayRef.overlayElement.contains(target);

    if (!clickedTrigger && !clickedOverlay) {
      this.closeDropdown();
    }
  }
}
