import { FormBuilder, FormGroup } from "@angular/forms";
import { SelectionFormControl, StringFormControl } from "@nat/utils";
import { LibraryRequirementsResponse } from "../../../apis/catalog/library";
import { IntVerbose } from "../../../apis/game/campaigns";

export class LibraryForm extends FormGroup {
    public static NAME = "name";
    public static PUBLICATION = "publication";
    public static PRIVACY = "privacy";
    public static PERMISSIONS = "permissions";

    public readonly name: StringFormControl;
    public readonly publication: SelectionFormControl<IntVerbose>;
    public readonly privacy: SelectionFormControl<IntVerbose>;
    public readonly permissions: SelectionFormControl<any>;

    private setPermissions: any[] = []

    constructor(requirements: LibraryRequirementsResponse, formBuilder: FormBuilder = new FormBuilder()) {
        super(formBuilder.group({
            name: new StringFormControl(requirements.nameRequirement),
            publication: new SelectionFormControl(requirements.publicationRequirement),
            privacy: new SelectionFormControl(requirements.privacyRequirement),
            permissions: new SelectionFormControl(requirements.permissionsRequirement)
        }).controls)

        this.name = this.get(LibraryForm.NAME) as StringFormControl;
        this.publication = this.get(LibraryForm.PUBLICATION) as SelectionFormControl<IntVerbose>;
        this.privacy = this.get(LibraryForm.PRIVACY) as SelectionFormControl<IntVerbose>;
        this.permissions = this.get(LibraryForm.PERMISSIONS) as SelectionFormControl<any>; 
    }

    onPermissionChange(checked: boolean,  memberId: string, permission: IntVerbose) {
        // this.setPermissions.push({memberId: memberId, permission: permission});

        if (checked) {
            this.setPermissions.push({memberId: memberId, permission: permission});
        }

        else if (this.setPermissions.map(x => x.permission.value).includes(permission.value)) {
            this.setPermissions = this.setPermissions.filter(x => x.permission.value !== permission.value)
        }

        this.permissions.setValue(this.setPermissions)
        this.permissions.markAsDirty();
        this.permissions.updateValueAndValidity()
    }
}