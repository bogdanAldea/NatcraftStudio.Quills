import { FormBuilder, FormGroup } from "@angular/forms";
import { EmailFormControl, SelectionFormControl, StringFormControl } from "@nat/utils";
import { IntVerbose, InviteRequirementResponse, NewInviteRequest } from "../../../apis/game/campaigns";

export class InviteForm extends FormGroup {
    public static EMAIL_ADDRESS = 'emailAddress';
    public static CAMPAIGN_ROLE = 'campaignRole';

    public readonly emailAddress: EmailFormControl;
    public readonly campaignRole: SelectionFormControl<IntVerbose>;

    constructor(requirement: InviteRequirementResponse, formBuilder: FormBuilder = new FormBuilder()) {
        super(formBuilder.group({
            emailAddress: new EmailFormControl(requirement.emailAddressRequirement),
            campaignRole: new SelectionFormControl(requirement.campaignRoleRequirement)
        }).controls)

        this.emailAddress = this.get(InviteForm.EMAIL_ADDRESS) as EmailFormControl;
        this.campaignRole = this.get(InviteForm.CAMPAIGN_ROLE) as SelectionFormControl<IntVerbose>;
    }

    get toRequest(): NewInviteRequest {
        return {
            invitedPersonEmail: this.emailAddress.value,
            memberRoleCode: this.campaignRole.value.value
        }
    }
}