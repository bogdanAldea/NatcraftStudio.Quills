import { Validators } from "@angular/forms";
import { AbstractFormControl, AbstractFormRequirement } from "./fields.abstract";

export class CollectionControl<T> extends AbstractFormControl<T> {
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