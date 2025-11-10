import { Validators, ValidatorFn } from '@angular/forms';
import { BaseFormControl } from './control.abstract';

export class StringFormControl extends BaseFormControl<string> {
  constructor(private readonly requirement?: any, defaultValue?: string) {
    super(requirement, defaultValue ?? '');
  }

  protected override buildValidators(): ValidatorFn[] {
    const v: ValidatorFn[] = [];

    if (this.requirement?.isRequired?.value) {
      v.push(this.withMessage(Validators.required, 'required', this.requirement.isRequired.errorMessage));
    }

    const min = this.requirement?.minimumLength?.value;
    if (typeof min === 'number') {
      v.push(this.withMessage(Validators.minLength(min), 'minlength', this.requirement.minimumLength!.errorMessage));
    }
    
    const max = this.requirement?.maximumLength?.value;
    if (typeof max === 'number') {
      v.push(this.withMessage(Validators.maxLength(max), 'maxlength', this.requirement.maximumLength!.errorMessage));
    }

    return v;
  }
}
