import { AbstractControlOptions, AsyncValidatorFn, FormControl, ValidationErrors, ValidatorFn, Validators } from "@angular/forms";
import { ControlErrorHandler } from "./fields.error";
import { ValidationRegistryHandler } from "./fields.validation";

export interface ValidatorRegistrationContext {
    isApplicable: boolean;
    validatorFn: ValidatorFn;
    error: string;
    message: string;
}

export interface RequirementOfBoolean {
    value: boolean;
    errorMessage: string;
}

export interface AbstractFormRequirement<T = any> {
    isRequired: RequirementOfBoolean;
    isDisabled: RequirementOfBoolean;
    value?: T | undefined;
}

export abstract class AbstractFormControl<T> extends FormControl {
    protected readonly _controlErrorHandler = new ControlErrorHandler();
    protected readonly _validationRegistryHandler = new ValidationRegistryHandler();

    protected constructor(requirement?: AbstractFormRequirement<T>, value?: T) {
        super(requirement?.value ?? value)
        this.finalizeValidators();
    }
    

    protected setRequirementValidations(context: ValidatorRegistrationContext): this {
        if (context.isApplicable) {
            this.registerValidatorWithMessage(
                context.validatorFn,
                context.error,
                context.message
            );
        }

        this.setErrorMessage(
            context.error,
            context.message
        );

        this.finalizeValidators();
        return this;
    }

    protected finalizeValidators(baseOpts?: AbstractControlOptions | null): void {
        const composed = this._validationRegistryHandler.composeOptions(baseOpts);

        

        if (composed?.validators) 
            super.setValidators(composed.validators);

        if (composed?.asyncValidators) 
            super.setAsyncValidators(composed.asyncValidators);

        super.updateValueAndValidity({ emitEvent: false });
  }

    protected registerValidator(validatorFn: ValidatorFn): void {
        this._validationRegistryHandler.register(validatorFn);
    }

    protected registerAsyncValidator(asyncValidatorFn: AsyncValidatorFn): void {
        this._validationRegistryHandler.registerAsync(asyncValidatorFn);
    }

    protected registerValidatorWithMessage(validator: ValidatorFn, key: string, message: string): void {
        this._validationRegistryHandler.registerWithMessage(validator, key, message);
    }

    protected setErrorMessage(errorKey: string, message: string): void {
        this._controlErrorHandler.errors = (this.errors ?? {}) as ValidationErrors;
        this._controlErrorHandler.setMessage(errorKey, message);
        super.setErrors(this._controlErrorHandler.errors);
    }

    protected clearError(errorKey: string): void {
        this._controlErrorHandler.errors = (this.errors ?? {}) as ValidationErrors;
        this._controlErrorHandler.clear(errorKey);
        super.setErrors(this._controlErrorHandler.errors);
    }

    public get error(): string {
        this._controlErrorHandler.errors = (this.errors ?? {}) as ValidationErrors;
        return this._controlErrorHandler.first;
    }

    public get errorMessages(): string[] {
        this._controlErrorHandler.errors = (this.errors ?? {}) as ValidationErrors;
        return this._controlErrorHandler.all;
    }
}