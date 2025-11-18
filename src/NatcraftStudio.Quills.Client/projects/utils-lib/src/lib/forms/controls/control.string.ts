import { Validators, ValidatorFn } from '@angular/forms';
import { AbstractFormRequirement, BaseFormControl, StringRequirement } from './control.abstract';

export class StringFormControl extends BaseFormControl<string> {
  public constructor(readonly requirement?: StringRequirement) {
        super(requirement)

        this.setRequirementValidations({
            isApplicable: requirement?.isRequired.value ?? false,
            validatorFn: Validators.required,
            error: "required",
            message: requirement?.isRequired.errorMessage ?? ""
        });
        
        this.setRequirementValidations({
            isApplicable: true,
            validatorFn: Validators.minLength(requirement!.minimumLength.value),
            error: "minlength",
            message: requirement?.minimumLength.errorMessage ?? ""
        });

        this.setRequirementValidations({
            isApplicable: true,
            validatorFn: Validators.maxLength(requirement!.maximumLength.value),
            error: "maxlength",
            message: requirement?.maximumLength.errorMessage ?? ""
        });
    }
}

export class ChipFormControl extends BaseFormControl<string> {
    public constructor(readonly requirement?: any) {
        super(requirement)

        this.setRequirementValidations({
            isApplicable: requirement?.isRequired.value ?? false,
            validatorFn: Validators.required,
            error: "required",
            message: requirement?.isRequired.errorMessage ?? ""
        });
    }
}