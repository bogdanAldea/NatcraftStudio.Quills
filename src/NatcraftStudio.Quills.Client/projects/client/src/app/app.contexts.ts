import { BaseNavigationContext, Group, IGroup, ILink, LinkResult, NavigationalLink } from "@nat/ui";
import { linkGroups, LinkGroupSet } from "./app.links";

export class MainNavigationContext extends BaseNavigationContext<IGroup<ILink<LinkResult>>> {   
    override isActive(): boolean {
        return this.getFullPath().includes("/main");
    }
    
    override getLinkGroups(): IGroup<ILink<LinkResult>>[] | undefined {
        return linkGroups
        .filter(group => this._getByGroupSet(group, LinkGroupSet.Main))
        .map(group => this._buildReconstructedGroup(group))
    }

    private _getByGroupSet(group: IGroup<ILink<LinkResult>>, groupSet: string): boolean {
        return group.groupSet === groupSet;
    }

    private _buildReconstructedGroup(group: IGroup<ILink<LinkResult>>): IGroup<ILink<LinkResult>> {
        const recLinks = group.links.map(link => this._buildReconstructedLink(link))
         return new Group(group.id, group.label, group.groupSet, group.sortId, recLinks);
    }

    private _buildReconstructedLink(oldLink: ILink<LinkResult>): ILink<LinkResult> {
        return NavigationalLink.createNotScoped(
            oldLink.id,
            oldLink.icon,
            oldLink.label,
            `main/${oldLink.toDestination()}`
        )
    }
}

export class CampaignNavigationContext extends BaseNavigationContext<IGroup<ILink<LinkResult>>> {
    override isActive(): boolean {
        const isOnCampaignsPath = this.getFullPath().includes('/campaigns/');
        const hasCampaignId = this._campaignId !== null;
        return isOnCampaignsPath && hasCampaignId;
    }
    
    override getLinkGroups(): IGroup<ILink<LinkResult>>[] | undefined {
        if (this._campaignId === undefined)
            return;

        return linkGroups
            .filter(group => this._getByGroupName(group, LinkGroupSet.Campaign))
            .map(group => this._buildReconstructedGroup(group));
    }

    private get _campaignId(): string | null {
         return this.getParam('campaignId');
    }

    private _getByGroupName(group: IGroup<ILink<LinkResult>>, name: string): boolean {
        return group.groupSet === name;
    }

    private _buildReconstructedGroup(group: IGroup<ILink<LinkResult>>): IGroup<ILink<LinkResult>> {
        const recLinks = group.links.map(link => this._buildReconstructedLink(link, this._campaignId!))
         return new Group(group.id, group.label, group.groupSet, group.sortId, recLinks);
    }

    private _buildReconstructedLink(oldLink: ILink<LinkResult>, campaignId: string): ILink<LinkResult> {
        return NavigationalLink.createNotScoped(
            oldLink.id,
            oldLink.icon,
            oldLink.label,
            `main/campaigns/${campaignId}/${oldLink.toDestination()}`
        )
    }
}