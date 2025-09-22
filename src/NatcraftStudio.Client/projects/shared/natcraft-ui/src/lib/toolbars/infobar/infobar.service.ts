import { Injectable } from "@angular/core";
import type  { InfobarWidget } from "./infobar.widget";

@Injectable({providedIn: 'root'})
export class InfobarService {
    private _widgets: InfobarWidget[] = [];

    setWidgets(widgets: InfobarWidget[]): void { 
        this._widgets = [...(widgets ?? [])]; 
    }

    getWidgets(): InfobarWidget[] { 
        return this._widgets; 
    }

    addWidget(widget: InfobarWidget) {
        if (this._widgets.some(w => w.id === widget.id)) return;
        this._widgets.push(widget);
    }

    updateInputs(id: string, inputs: Record<string, any>) {
        const idx = this._widgets.findIndex(w => w.id === id);
        if (idx >= 0) this._widgets[idx] = { ...this._widgets[idx], inputs: { ...this._widgets[idx].inputs, ...inputs } };
    }

    removeWidget(id: string) {
        const i = this._widgets.findIndex(w => w.id === id);
        if (i >= 0) this._widgets.splice(i, 1);
    }

    clear() { this._widgets = []; }
}