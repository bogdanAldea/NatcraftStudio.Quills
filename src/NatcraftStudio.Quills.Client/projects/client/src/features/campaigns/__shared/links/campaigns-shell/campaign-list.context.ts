import { BaseNavigationContext } from "../../../../../core/navigation/common.index";

export class CampaignListGroupNavigationContext extends BaseNavigationContext {
    protected override setAbsolutePath(): void {
        this._absolutePath = "main/campaigns";
    }
}