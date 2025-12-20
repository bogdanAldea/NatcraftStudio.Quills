import { MemberResponse } from "../../../apis/game/campaigns";
import { PlayerResponse } from "../../../apis/game/players";
import { AccountResponse } from "../../../apis/system/accounts";

export interface UserContextModel {
    account: Readonly<AccountResponse>;
    members: ReadonlyArray<MemberResponse>;
    players: ReadonlyArray<PlayerResponse>;
}