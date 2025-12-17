import { FormBuilder, FormGroup } from "@angular/forms";
import { ChipFormControl, FileFormControl, SelectionFormControl, StringFormControl } from "@nat/utils";
import { IntVerbose } from "../../../apis/game/campaigns";
import { AssetDefinitionRequirementOption, AssetRequirementResponse, AssetTemplateRequirementOption, LibraryRequirementOption } from "../../../apis/catalog/assets";
import { AssetRequestModel } from "../__shared/models/asset.model";

export class AssetForm extends FormGroup {
    public static NAME = "name";
    public static TAGS = "tags";
    public static PUBLICATION = "publication";
    public static PICTURE = "picture";
    public static LIBRARY = "library";
    public static DEFINITION = "definition";
    public static TEMPLATE = "template";

    private readonly requirement: AssetRequirementResponse;

    public readonly name: StringFormControl;
    public readonly tags: ChipFormControl;
    public readonly picture: FileFormControl;
    public readonly publication: SelectionFormControl<IntVerbose>;
    public readonly library: SelectionFormControl<LibraryRequirementOption>;
    public readonly definition: SelectionFormControl<AssetDefinitionRequirementOption>;
    public readonly template: SelectionFormControl<AssetTemplateRequirementOption>;

    constructor(requirement: AssetRequirementResponse, formBuilder: FormBuilder = new FormBuilder()) {
        super(formBuilder.group({
            name: new StringFormControl(requirement.nameRequirement),
            tags: new ChipFormControl(requirement.tagsRequirement),
            picture: new FileFormControl(requirement.pictureRequirement),
            publication: new SelectionFormControl(requirement.publicationRequirement),
            library: new SelectionFormControl(requirement.libraryRequirement),
            definition: new SelectionFormControl(requirement.assetDefinitionRequirement),
            template: new SelectionFormControl(requirement.assetTemplateRequirement)
        }).controls)

        this.requirement = requirement;

        this.name = this.get(AssetForm.NAME) as StringFormControl;
        this.tags = this.get(AssetForm.TAGS) as ChipFormControl;
        this.picture = this.get(AssetForm.PICTURE) as FileFormControl;
        this.publication = this.get(AssetForm.PUBLICATION) as SelectionFormControl<IntVerbose>;
        this.library = this.get(AssetForm.LIBRARY) as SelectionFormControl<LibraryRequirementOption>;
        this.definition = this.get(AssetForm.DEFINITION) as SelectionFormControl<AssetDefinitionRequirementOption>;
        this.template = this.get(AssetForm.TEMPLATE) as SelectionFormControl<AssetTemplateRequirementOption>;
    }

    onPublicationChange(checked: boolean, value: IntVerbose) {
        const checkedMatchesFormValue = this.publication.value?.value === value.value;
        
        if (checked) {
            this.publication.setValue(value);              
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

    toRequest(): AssetRequestModel {
        return {
            name: this.name.value,
            tags: this.tags.value,
            pictureFile: this.picture.value,
            assetCode: this.definition.value.data.assetCode,
            publication: this.publication.value,
            library: this.library.value.id,
            definition: this.definition.value.id,
            template: this.template.value.id
        }
    }
}