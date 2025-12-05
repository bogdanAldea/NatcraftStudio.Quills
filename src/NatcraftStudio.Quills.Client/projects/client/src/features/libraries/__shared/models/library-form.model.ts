import { LibraryRequirementsResponse } from "../../../../apis/catalog/library";
import { MemberResponse } from "../../../../apis/game/campaigns";
import { AccountResponse } from "../../../../apis/system/accounts";
import { LibraryForm } from "../../library-editor/library-editor.form";

export interface LibraryFormPageViewModel {
  form: LibraryForm;
  requirements: Readonly<LibraryRequirementsResponse>;
  members: ReadonlyArray<MemberAccount>;
}

export interface MemberAccount {
  member: Readonly<MemberResponse>;
  account: Readonly<AccountResponse>;
}