import { BaseNavigationContext, ILink, ILinkGroup, LinkGroup, LinkResult, NavigationalIconLink } from "@shared/natcraft-ui";
import { QuillsGroupNames, QuillsLinkGroups } from "./quills.links";

export class MainNavigationContext extends BaseNavigationContext {
    override isActive(): boolean {
        return this.getFullPath().includes("/main");
    }

    override getLinkGroups(): LinkGroup<ILink<LinkResult>>[] | undefined {
        return QuillsLinkGroups
            .filter(group => this._getByGroupName(group, QuillsGroupNames.Main))
            .map(group => this._buildReconstructedGroup(group));
    }

    private _getByGroupName(group: LinkGroup<ILink<LinkResult>>, name: string): boolean {
        return group.groupName === name;
    }

    private _buildReconstructedGroup(group: ILinkGroup<ILink<LinkResult>>): ILinkGroup<ILink<LinkResult>> {
        const recLinks = group.links.map(link => this._buildReconstructedLink(link))
         return new LinkGroup(group.id, recLinks, group.label, group.sortId, group.groupName);
    }

    private _buildReconstructedLink(oldLink: ILink<LinkResult>): ILink<LinkResult> {
        return new NavigationalIconLink({
            ...oldLink,
            route: `quills/main/${oldLink.toDestination()}`
        })
    }
}

export class CampaignNavigationContext extends BaseNavigationContext {
    override isActive(): boolean {
        const isOnCampaignsPath = this.getFullPath().includes('/campaigns/');
        const hasCampaignId = this._campaignId !== null;
        return isOnCampaignsPath && hasCampaignId;
    }

    override getLinkGroups(): LinkGroup<ILink<LinkResult>>[] | undefined {
        if (this._campaignId === undefined)
            return;

        return QuillsLinkGroups
            .filter(group => this._getByGroupName(group, QuillsGroupNames.Campaign))
            .map(group => this._buildReconstructedGroup(group));
    }

    private get _campaignId(): string | null {
         return this.getParam('campaignId');
    }

    private _getByGroupName(group: LinkGroup<ILink<LinkResult>>, name: string): boolean {
        return group.groupName === name;
    }

    private _buildReconstructedGroup(group: ILinkGroup<ILink<LinkResult>>): ILinkGroup<ILink<LinkResult>> {
        const recLinks = group.links.map(link => this._buildReconstructedLink(link, this._campaignId!))
         return new LinkGroup(group.id, recLinks, group.label, group.sortId, group.groupName);
    }

    private _buildReconstructedLink(oldLink: ILink<LinkResult>, campaignId: string): ILink<LinkResult> {
        return new NavigationalIconLink({
            ...oldLink,
            route: `quills/main/campaigns/${campaignId}/${oldLink.toDestination()}`
        })
    }

}