import { CommonModule, NgTemplateOutlet } from '@angular/common';
import { Component, forwardRef, Input, TemplateRef, ViewChild } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'lib-input-field',
  imports: [NgTemplateOutlet, CommonModule],
  templateUrl: './input-field.html',
  styleUrl: './input-field.scss',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => InputField),
      multi: true,
    },
  ],
})
export class InputField implements ControlValueAccessor {
  @Input() template: 'input' | 'textarea' = 'input';
  @Input() disabled: boolean = false;
  @Input() placeholder: string = "";
  @Input() va: string = "";

  @ViewChild('input', { static: true }) input!: TemplateRef<any>;
  @ViewChild('textarea', { static: true }) textarea!: TemplateRef<any>;

  private _value: string = this.va;

  get templates() {
    return { input: this.input, textarea: this.textarea };
  }

  get templateContext() {
    return {
      value: this.value,
      disabled: this.disabled,
      placeholder: this.placeholder,
      onInput: this.handleInput.bind(this),
      onBlur: this.handleBlur.bind(this),
    };
  }

  get value() {
    return this._value;
  }

  set value(value: string) {
    this._value = value;
    this.onChange(this._value);
  }

  writeValue(val: any): void {
    this._value = val ?? '';
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  handleInput(e: Event) {
    const v = (e.target as HTMLInputElement | HTMLTextAreaElement).value;
    this.value = v;
    this.onChange(v);
  }

  handleBlur() {
    this.onTouched();
  }

  private onChange: (val: any) => void = () => {};
  private onTouched: () => void = () => {};
}
