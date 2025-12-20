import { AbstractActivatableNavigationContext, AbstractLinkContext, BaseLinkOptions, Group } from "@nat/ui";

export class GlobalGroupNavigationContext extends AbstractActivatableNavigationContext {
    
    override isActive(): boolean {
        return this._routeContext.url.includes("/main");
    }

    protected override setAbsolutePath(): void {
        this._absolutePath = "/main"
    }

    protected override setGroupFilters(): void {
    }

    protected override setLinkFilters(): void {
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
        this._absolutePath = `/main/campaigns/${campaignId}`;
    }

    protected override setGroupFilters(): void {
        const campaignId = this._routeContext.params['campaignId'];
        const member = this._user.members.find(member => member.campaignId === campaignId);

        this.groupFilters.push((group: Group) => {
            return group.permissions.some(permission => member?.memberRole.value === permission)
        })
    }

    protected override setLinkFilters(): void {
        const campaignId = this._routeContext.params['campaignId'];
        const member = this._user.members.find(member => member.campaignId === campaignId);

        this.linkFilters.push((link: AbstractLinkContext<BaseLinkOptions>) => {
             return link.baseModel.permissions.value?.some(permission => member?.memberRole.value === permission)
        })
    }
}