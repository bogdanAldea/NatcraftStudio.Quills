import { FormGroup, FormBuilder } from "@angular/forms";
import { StringFormControl, FileFormControl, SelectionFormControl, ChipFormControl } from "@nat/utils";
import { IntVerbose, CampaignRequirementResponse } from "../../../apis/game/campaigns";
import { CampaignRequestModel } from "../__shared/models/campaign.model";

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
        const checkedMatchesFormValue = this.publication.value?.value === publication.value;
        
        if (checked) {
            this.publication.setValue(publication);              
        } 

        else if (checkedMatchesFormValue) {
            this.publication.setValue(null as any);            
        }

        this.publication.markAsDirty();
        this.publication.updateValueAndValidity();
    }

    isValid() {
        return this.isValid;
    }

    toRequest(): CampaignRequestModel {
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