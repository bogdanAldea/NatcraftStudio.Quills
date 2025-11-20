import { Component, inject } from '@angular/core';
import { MatButton } from '@angular/material/button';
import { WidgetServiceBus } from '@nat/ui';
import { DialogResult, DialogResultCode } from '../dialogs.result';

@Component({
  selector: 'natlib-dialog-template',
  imports: [MatButton],
  templateUrl: './dialog-template.html',
  styleUrl: './dialog-template.scss',
})
export class DialogTemplate {
    channedId = "dialogChannel"
    private widgetServiceBus = inject(WidgetServiceBus);

    ok() {
      const result: DialogResult<string> = { code: DialogResultCode.Confirm, value: "Confirmed" };
      this.widgetServiceBus.select(this.channedId, result);
    }

    cancel() {
      const result: DialogResult<string> = { code: DialogResultCode.Cancel, value: "Cancelled" };
      this.widgetServiceBus.select(this.channedId, result);
    }
}
