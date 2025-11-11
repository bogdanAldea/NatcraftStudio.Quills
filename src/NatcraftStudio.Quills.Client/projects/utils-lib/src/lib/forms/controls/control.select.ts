import { Validators } from '@angular/forms';
import { BaseFormControl, AbstractFormRequirement } from './control.abstract';

export class SelectionFormControl<T> extends BaseFormControl<T> {
  public constructor(readonly requirement?: AbstractFormRequirement, value?: T) {
        super(requirement, value)

        this.setRequirementValidations({
            isApplicable: requirement?.isRequired.value ?? false,
            validatorFn: Validators.required,
            error: "required",
            message: requirement?.isRequired.errorMessage ?? ""
        })
     }
}
