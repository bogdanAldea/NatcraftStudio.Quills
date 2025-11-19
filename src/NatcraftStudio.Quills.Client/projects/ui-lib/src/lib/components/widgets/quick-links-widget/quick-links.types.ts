import { BaseLinkContext, BaseLinkOptions, LinkResult } from "@nat/ui";
import { Widget } from "../widgets.types";
import { QuickLinksWidget } from "./quick-links-widget";

export class QuickLinkWidgetModel 
    extends Widget<{ label: string, items: BaseLinkContext<BaseLinkOptions>[]}, typeof QuickLinksWidget> {
    
    constructor(id: string, label: string, items: BaseLinkContext<BaseLinkOptions>[]) {
        super(id, QuickLinksWidget, { label, items })
    }
}