import { AbstractLinkContext, AbstractNavigationContext, BaseLinkOptions, Group } from "@nat/ui";

export class CampaignListLinkNavigationContext extends AbstractNavigationContext {
    protected override setAbsolutePath(): void {
        this._absolutePath = "main/campaigns";
    }

    protected override setGroupFilters(): void {
        // const campaignId = this._routeContext.params['campaignId'];
        // const member = this._user.members.find(member => member.campaignId === campaignId);

        // console.log('campaign list ctx', campaignId, member, this._groups)

        // this.groupFilters.push((group: Group) => {
        //     return group.permissions.some(permission => member?.memberRole.value === permission)
        // })
    }

    protected override setLinkFilters(): void {
        // const campaignId = this._routeContext.params['campaignId'];
        // const member = this._user.members.find(member => member.campaignId === campaignId);

        // this.linkFilters.push((link: AbstractLinkContext<BaseLinkOptions>) => {
        //         return link.baseModel.permissions.value?.some(permission => member?.memberRole.value === permission)
        // })
    }
}