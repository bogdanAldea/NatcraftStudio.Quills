import { BaseLinkOptions } from "../../linking/groups/types/group.abstract";
import { AbstractLinkContext } from "../../linking/types/abstract-link/abstract-link.type";
import { Widget } from "../widgets.types";
import { QuickLinksWidget } from "./quick-links-widget";

export class QuickLinkWidgetModel 
    extends Widget<{ label: string, items: AbstractLinkContext<BaseLinkOptions>[]}, typeof QuickLinksWidget> {
    
    constructor(id: string, label: string, items: AbstractLinkContext<BaseLinkOptions>[]) {
        super(id, QuickLinksWidget, { label, items })
    }
}