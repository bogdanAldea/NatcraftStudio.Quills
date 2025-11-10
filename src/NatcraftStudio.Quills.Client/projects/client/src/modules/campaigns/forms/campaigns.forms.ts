import { SelectionFormControl, StringFormControl } from "@nat/utils"
import { CampaignRequirementResponse, IntVerbose } from "../../../apis/game/campaigns";
import { FormBuilder, FormGroup } from "@angular/forms";

type CampaignFormModel = {
    title: StringFormControl;
    synopsis: StringFormControl;
    themes: StringFormControl;
    pictureFile: StringFormControl;
    pictureUrl: StringFormControl;
    mode: SelectionFormControl<IntVerbose>;
    publicaton: SelectionFormControl<IntVerbose>;
}

export class CampaignForm extends FormGroup<CampaignFormModel> {
    constructor(requirement: CampaignRequirementResponse) {
        super({
            title: new StringFormControl(requirement.titleRequirement, ""),
            synopsis: new StringFormControl(requirement.titleRequirement, ""),
            themes: new StringFormControl(requirement.titleRequirement, ""),
            pictureFile: new StringFormControl(requirement.titleRequirement, ""),
            pictureUrl: new StringFormControl(requirement.titleRequirement, ""),
            mode: new SelectionFormControl(requirement.modeRequirement, ""),
            publicaton: new SelectionFormControl(requirement.modeRequirement, ""),
        })
    }
}