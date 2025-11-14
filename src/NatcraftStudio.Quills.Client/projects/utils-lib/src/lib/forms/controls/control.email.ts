import { Validators } from "@angular/forms";
import { AbstractFormRequirement, BaseFormControl, EmailRequirement } from "./control.abstract";

export class EmailFormControl extends BaseFormControl<string> {
    constructor(readonly requirement?: EmailRequirement) {
        super(requirement)

       this.setRequirementValidations({
            isApplicable: requirement?.isRequired.value ?? false,
            validatorFn: Validators.required,
            error: "required",
            message: requirement?.isRequired.errorMessage ?? ""
        })

        this.setRequirementValidations({
            isApplicable: requirement?.isRequired.value ?? false,
            validatorFn: Validators.email,
            error: "email",
            message: requirement?.emailAddress.errorMessage ?? ""
        })
    }
}