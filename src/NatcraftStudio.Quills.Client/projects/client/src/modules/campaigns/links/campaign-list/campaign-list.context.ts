import { AbstractLinkContext, AbstractNavigationContext, BaseLinkOptions, Group } from "@nat/ui";

export class CampaignListLinkNavigationContext extends AbstractNavigationContext {
    protected override setAbsolutePath(): void {
        this._absolutePath = "main/campaigns";
    }

    protected override setGroupFilters(): void {

    }

    protected override setLinkFilters(): void {

    }
}