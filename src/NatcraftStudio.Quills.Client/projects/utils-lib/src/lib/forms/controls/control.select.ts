import { Validators, ValidatorFn } from '@angular/forms';
import { BaseFormControl } from './control.abstract';

export class SelectionFormControl<T> extends BaseFormControl<T> {
  constructor(private readonly requirement?: any, defaultValue?: T) {
    super(requirement, defaultValue as T);
  }

  protected override buildValidators(): ValidatorFn[] {
    const v: ValidatorFn[] = [];
    if (this.requirement?.isRequired?.value) {
      v.push(this.withMessage(Validators.required, 'required', this.requirement.isRequired.errorMessage));
    }
    
    return v;
  }
}
