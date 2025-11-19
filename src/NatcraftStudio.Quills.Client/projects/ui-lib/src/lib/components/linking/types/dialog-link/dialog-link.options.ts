import { ComponentType } from "@angular/cdk/overlay";
import { MatDialogConfig } from "@angular/material/dialog";

export interface DialogLinkOptions<TData, TComponent> {
  readonly data: TData;
  readonly component: ComponentType<TComponent>;
  readonly config?: Omit<MatDialogConfig<TData>, 'data'>;
}