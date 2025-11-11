import { Validators } from "@angular/forms"
import { BaseFormControl, AbstractFormRequirement } from "./control.abstract"

export class FileFormControl extends BaseFormControl<string> {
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