import { ValidatorFn, AsyncValidatorFn, AbstractControl, ValidationErrors, AbstractControlOptions, Validators } from "@angular/forms";

export class ValidationRegistryHandler {
    private sync: ValidatorFn[] = [];
    private async: AsyncValidatorFn[] = [];

    register(value: ValidatorFn): void { 
        this.sync.push(value); 
    }
    
    registerAsync(value: AsyncValidatorFn): void { 
        this.async.push(value); 
    }

    registerWithMessage(value: ValidatorFn, key: string, message: string) {
        this.register(this.withMessage(value, key, message));
    }

    withMessage(validator: ValidatorFn, key: string, message: string): ValidatorFn {
        return (control: AbstractControl): ValidationErrors | null => {
            const result = validator(control);

            if (!result) 
                return null;

            const next: ValidationErrors = { ...result };

            if (next[key]) next[key] = { 
                ...(typeof next[key] === 'object' ? next[key] : {}), 
                message 
            };
            
            return next;
        };
    }

    composeOptions(base?: AbstractControlOptions | null): AbstractControlOptions | null {
        const composed = this.sync.length ? Validators.compose(this.sync) : null;
        const composedAsync = this.async.length ? Validators.composeAsync(this.async) : null;
        if (!base && !composed && !composedAsync) return null;
        return { ...(base ?? {}), validators: composed, asyncValidators: composedAsync };
  }
}