import { FormBuilder, FormGroup } from "@angular/forms";
import { CampaignCacheResponse, CampaignRequirementsResponse, IVerboseOfInt32, CollectionPropertyRequirementOfPublicationSettingCode as PublicationCode } from "@shared/natcraft-auth";
import { CollectionControl, StringControl } from "@shared/natcraft-ui";

export class CampaignProfileForm extends FormGroup {
    public static TITLE = "title";
    public static SYNOPSIS = "synopsis";
    public static TAGS = "tags"

    public readonly title: StringControl = this.get(CampaignProfileForm.TITLE) as StringControl;
    public readonly synopsis: StringControl = this.get(CampaignProfileForm.SYNOPSIS) as StringControl;
    public readonly tags: StringControl = this.get(CampaignProfileForm.TAGS) as StringControl;

    constructor(requirements: CampaignRequirementsResponse, progress: CampaignCacheResponse, formBuilder: FormBuilder = new FormBuilder()) {
        super(formBuilder.group({
            title: new StringControl(requirements.titleRequirement, progress.title),
            synopsis: new StringControl(requirements.synopsisRequirement, progress.synopsys ?? ""),
            tags: new StringControl(requirements.themesRequirement, progress.tags.join(", "))
        }).controls)
    }
}

export class CampaignPictureForm extends FormGroup {
    public static FILE = "file";
    public static URL = "url";

    public readonly file: StringControl = this.get(CampaignPictureForm.FILE) as StringControl;
    public readonly url: StringControl = this.get(CampaignPictureForm.URL) as StringControl;

    constructor(requirements: CampaignRequirementsResponse, progress: CampaignCacheResponse, formBuilder: FormBuilder = new FormBuilder()) {
        super(formBuilder.group({
            file: new StringControl(),
            url: new StringControl(requirements.pictureRequirement, progress.picture?.path)
        }).controls)
    }
}

export class CampaignSettingsForm extends FormGroup {
    public static MODE = "mode";
    public static PUBLICATION = "publication";

    public readonly publication: CollectionControl<IVerboseOfInt32> = this.get(CampaignSettingsForm.PUBLICATION) as CollectionControl<IVerboseOfInt32>;

    constructor(requirements: CampaignRequirementsResponse, progress: CampaignCacheResponse, formBuilder: FormBuilder = new FormBuilder()) {
        super(formBuilder.group({
            publication: new CollectionControl<IVerboseOfInt32>(requirements.publicationRequirement, progress.publication)
        }).controls)
    }
}