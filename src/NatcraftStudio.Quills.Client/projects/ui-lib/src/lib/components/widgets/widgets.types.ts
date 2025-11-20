import { Type } from "@angular/core";

export abstract class Widget<TInput, TComponent extends Type<any>> {
  constructor(
    public readonly id: string,
    public readonly component: TComponent,
    public readonly inputs: TInput
  ) {}
}