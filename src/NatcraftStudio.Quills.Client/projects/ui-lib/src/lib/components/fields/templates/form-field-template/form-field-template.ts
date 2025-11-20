import { Component, Input } from '@angular/core';

@Component({
  selector: 'natlib-form-field-template',
  imports: [],
  templateUrl: './form-field-template.html',
  styleUrl: './form-field-template.scss',
})
export class FormFieldTemplate {
  @Input() label = '';
  @Input() description = '';
}
