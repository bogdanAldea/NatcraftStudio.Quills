import { inject } from "@angular/core";
import { FormGroup } from "@angular/forms";
import { Router, ActivatedRoute } from "@angular/router";
import { DropdownHelper, SnackbarService, WidgetServiceBus } from "@nat/ui";
import { IEditorForm } from "./editor.form";
import { MonoTypeOperatorFunction, Observable, OperatorFunction } from "rxjs";
import { HttpErrorResponse } from "@angular/common/http";

export abstract class EditorPage<TForm extends IEditorForm<TRequest>, TRequest, TRequirements> {
    private readonly snackbarService = inject(SnackbarService);
    private readonly router = inject(Router);
    private readonly route = inject(ActivatedRoute);
    public readonly dropdownHelper = DropdownHelper;

    public form: TForm | undefined;
    public data$: Observable<TRequirements> | undefined;
    protected selectedResourceId: string | undefined;
    protected isEditMode: boolean = false;

    protected initializePage(): void {
        this.setEditorMode();

        this.data$ = this.getRequirementsForMode().pipe(
            this.setProperties()
        )
    }

    protected submit() {
        if (this.form) {
            const request = this.form.toRequest();
            let delegate$: Observable<string>;

            this.isEditMode && this.selectedResourceId
                ? delegate$ = this.update(this.selectedResourceId, request)
                : delegate$ = this.create(request);

            delegate$.subscribe({
                next: () => this.onSuccessSubmit(),
                error: (response: HttpErrorResponse) => this.onFailureSubmit(response)
            })
        }
    }

    protected abstract create(request: TRequest): Observable<string>;
    protected abstract update(id: string, request: TRequest): Observable<string>;
    protected abstract getCreateRequirements(): Observable<TRequirements>;
    protected abstract getUpdateRequirements(): OperatorFunction<string, TRequirements>;
    protected abstract selectedResourceId$(): Observable<string>;
    protected abstract setProperties(): MonoTypeOperatorFunction<TRequirements>;

    private getRequirementsForMode(): Observable<TRequirements> {
        return this.isEditMode
            ? this.selectedResourceId$().pipe(this.getUpdateRequirements())
            : this.getCreateRequirements()
    }

    private setEditorMode(): void {
        this.isEditMode = this.route.snapshot.data["isEditMode"];
    }

    private onSuccessSubmit() {
        this.snackbarService.notify("Saving successfull");
        this.router.navigate(['../'], { relativeTo: this.route });
    }

    private onFailureSubmit(response: HttpErrorResponse) {
        this.snackbarService.notify(`Error: ${response.error.detail}`)
    }
}