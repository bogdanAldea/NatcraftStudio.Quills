import { AbstractActivatableNavigationContext, Group } from "@nat/ui";

export class GlobalGroupNavigationContext extends AbstractActivatableNavigationContext {
    
    override isActive(): boolean {
        return this._routeContext.url.includes("/main");
    }

    protected override setAbsolutePath(): void {
        this._absolutePath = "/main"
    }

    protected override setFilters(): void {
    }
}

export class CampaignGroupNavigationContext extends AbstractActivatableNavigationContext {
    override isActive(): boolean {
        const campaignId = this._routeContext.params['campaignId'];

        const isOnCampaignsPath = this._routeContext.url.includes("/campaigns");
        const hasCampaignId = campaignId !== null && campaignId !== undefined;

        return isOnCampaignsPath && hasCampaignId;
    }

    protected override setAbsolutePath(): void {
        const campaignId = this._routeContext.params['campaignId'];
        this._absolutePath = `main/campaigns/${campaignId}`;
    }

    protected override setFilters(): void {
        const campaignId = this._routeContext.params['campaignId'];

        const member = this._user.members.find(member => member.campaignId === campaignId);

        this.filters.push((group: Group) => group.permissions.some(permission => member?.memberRole.value === permission))
    }
}