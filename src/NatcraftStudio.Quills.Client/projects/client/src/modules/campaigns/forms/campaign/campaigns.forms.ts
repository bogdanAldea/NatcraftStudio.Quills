import { ChipFormControl, FileFormControl, SelectionFormControl, StringFormControl } from "@nat/utils"
import { FormArray, FormBuilder, FormGroup } from "@angular/forms";
import { CampaignRequestModel } from "./campaign.model";
import { IntVerbose, CampaignRequirementResponse } from "../../../../apis/game/campaigns";

type CampaignFormModel = {
    title: StringFormControl;
    synopsis: StringFormControl;
    // themes: StringFormControl;
    // pictureFile: StringFormControl;
    // pictureUrl: StringFormControl;
    // mode: SelectionFormControl<IntVerbose>;
    // publicaton: SelectionFormControl<IntVerbose>;
}

export class CampaignForm extends FormGroup {
    public static TITLE = "title";
    public static SYNOPSIS = "synopsis";
    public static TAGS = "tags";
    public static PICTURE = "picture";
    public static PICTURE_FILE = "pictureFile"
    public static MODE = "mode";
    public static PUBLICATIONS = 'publication';

    public readonly title: StringFormControl;
    public readonly synopsis: StringFormControl;
    public readonly tags: StringFormControl;
    public readonly pictureFile: FileFormControl;
    public readonly mode: SelectionFormControl<IntVerbose>;
    public readonly publication: SelectionFormControl<IntVerbose>;

    constructor(requirement: CampaignRequirementResponse, formBuilder: FormBuilder = new FormBuilder()) {
        super(formBuilder.group({
            title: new StringFormControl(requirement.titleRequirement),
            synopsis: new StringFormControl(requirement.synopsisRequirement),
            tags: new ChipFormControl(requirement.tagsRequirement),
            pictureFile: new FileFormControl(requirement.pictureRequirement),
            mode: new SelectionFormControl(requirement.modeRequirement),
            publication: new SelectionFormControl(requirement.publicationRequirement),
        }).controls)

        this.title = this.get(CampaignForm.TITLE) as StringFormControl;
        this.synopsis = this.get(CampaignForm.SYNOPSIS) as StringFormControl;
        this.tags = this.get(CampaignForm.TAGS) as StringFormControl;
        this.pictureFile = this.get(CampaignForm.PICTURE_FILE) as FileFormControl;
        this.mode = this.get(CampaignForm.MODE) as SelectionFormControl<IntVerbose>;
        this.publication = this.get(CampaignForm.PUBLICATIONS) as SelectionFormControl<IntVerbose>;
    }

    onPublicationChange(checked: boolean, publication: IntVerbose) {
        const ctrl = this.publication;
        if (checked) {
            ctrl.setValue(publication);              
        } else if (ctrl.value?.value === publication.value) {
            ctrl.setValue(null as any);            
        }
        ctrl.markAsDirty();
        ctrl.updateValueAndValidity();
    }

    isValid() {
        const titleIsValid = this.title.valid;
        const synopsisIsValid = this.synopsis.valid;
        const tagsIsValid = this.tags.valid;
        const modeIsValid = this.mode.valid;
        const publicationIsValid = this.publication.valid;
        const pictureIsValid = this.pictureFile.valid

        return titleIsValid && synopsisIsValid && tagsIsValid && modeIsValid && publicationIsValid && pictureIsValid
    }

    get toRequest(): CampaignRequestModel {
        return {
            title: this.title.value,
            synopsis: this.synopsis.value,
            tags: this.tags.value,
            pictureFile: this.pictureFile.value,
            mode: this.mode.value,
            publication: this.publication.value
        }
    }
}