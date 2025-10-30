import { BaseNavigationContext } from "@nat/ui";

export class MainGroupNavigationContext extends BaseNavigationContext {
    override setAbsolutePath(): void {
        this.path = "main"
    }

    override isActive(): boolean {
        return this.getFullPath().includes("/main");
    }
}

export class CampaignGroupNavigationContext extends BaseNavigationContext {
    override setAbsolutePath(): void {
        console.log('camp id', this._campaignId)
        this.path = `main/campaigns/${this._campaignId}`;
    }

    override isActive(): boolean {
        const isOnCampaignsPath = this.getFullPath().includes('/campaigns/');
        const hasCampaignId = this._campaignId !== null && this._campaignId !== undefined;
        return isOnCampaignsPath && hasCampaignId;
    }

    private get _campaignId(): string | null {
         return this.getParam('campaignId');
    }
}