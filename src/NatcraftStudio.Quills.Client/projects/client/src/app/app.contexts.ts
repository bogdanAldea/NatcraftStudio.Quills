// import { BaseNavigationContext, Group } from "@nat/ui";

// export class MainGroupNavigationContext extends BaseNavigationContext {
//     override setFilters() {
//     }
//     override setAbsolutePath(): void {
//         this.path = "main"
//     }

//     override isActive(): boolean {
//         return this.getFullPath().includes("/main");
//     }
// }

// export class CampaignGroupNavigationContext extends BaseNavigationContext {
//     override setFilters() {
//         const member = this.roles.find(role => role.campaignId === this._campaignId);

//         this.filters = [
//             (group: Group) => group.permissions.some(permission => member?.role === permission)
//         ]
//     }
    
//     override setAbsolutePath(): void {
//         this.path = `main/campaigns/${this._campaignId}`;
//     }

//     override isActive(): boolean {
//         const isOnCampaignsPath = this.getFullPath().includes('/campaigns/');
//         const hasCampaignId = this._campaignId !== null && this._campaignId !== undefined;
//         return isOnCampaignsPath && hasCampaignId;
//     }

//     private get _campaignId(): string | null {
//          return this.getParam('campaignId');
//     }
// }