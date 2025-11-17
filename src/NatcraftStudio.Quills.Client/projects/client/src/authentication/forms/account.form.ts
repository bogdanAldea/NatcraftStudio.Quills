import { FormBuilder, FormGroup } from "@angular/forms";
import { BaseFormControl, StringFormControl } from "@nat/utils";
import { AccountRequest, AccountRequirementResponse } from "../../apis/system/accounts";

export class AccountForm extends FormGroup {
    public static FIRST_NAME = 'firstName';
    public static LAST_NAME = 'lastName';

    public readonly firstName: StringFormControl;
    public readonly lastName: StringFormControl;

    constructor(requirement: AccountRequirementResponse, formBuilder = new FormBuilder()) {
        super(formBuilder.group({
            firstName: new StringFormControl(requirement.firstName),
            lastName: new StringFormControl(requirement.lastName)
        }).controls)

        this.firstName = this.get(AccountForm.FIRST_NAME) as StringFormControl;
        this.lastName = this.get(AccountForm.LAST_NAME) as StringFormControl;
    }

    get toRequest(): AccountRequest {
        return {
            firstName: this.firstName.value,
            lastName: this.lastName.value
        }
    }
}