import { Validators } from "@angular/forms";
import { AbstractFormControl, AbstractFormRequirement } from "./fields.abstract";

export class StringControl extends AbstractFormControl<string> {
    public constructor(readonly requirement?: AbstractFormRequirement, value?: string) {
        super(requirement, value)

        this.setRequirementValidations({
            isApplicable: requirement?.isRequired.value ?? false,
            validatorFn: Validators.required,
            error: "required",
            message: requirement?.isRequired.errorMessage ?? ""
        })
        
    }
}