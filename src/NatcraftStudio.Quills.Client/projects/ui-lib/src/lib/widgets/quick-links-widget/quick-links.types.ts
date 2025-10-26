import { ILink, LinkResult } from "@nat/ui";
import { Widget } from "../widgets.types";
import { QuickLinksWidget } from "./quick-links-widget";

export class QuickLinkWidgetModel 
    extends Widget<{ items: ILink<LinkResult>[]}, typeof QuickLinksWidget> {
    
    constructor(id: string, items: ILink<LinkResult>[]) {
        super(id, QuickLinksWidget, { items })
    }
}