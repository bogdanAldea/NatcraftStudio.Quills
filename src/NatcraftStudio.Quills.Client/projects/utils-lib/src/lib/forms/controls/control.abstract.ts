import {
  FormControl,
  ValidatorFn,
  ValidationErrors,
  AbstractControl as NgAbstractControl,
} from '@angular/forms';

export abstract class BaseFormControl<T> extends FormControl {
  protected constructor(requirement?: any, defaultValue?: T) {
    const initial = ((requirement as any)?.value ?? defaultValue) as T;
    super(initial);

    this.setValidators(this.buildValidators());

    const isDisabled = (requirement as any)?.isDisabled?.value === true;
    if (isDisabled) this.disable({ emitEvent: false });

    this.updateValueAndValidity({ emitEvent: false });
  }

  protected abstract buildValidators(): ValidatorFn[];

  protected withMessage(validator: ValidatorFn, errorKey: string, message: string): ValidatorFn {
    return (control: NgAbstractControl): ValidationErrors | null => {
      const result = validator(control);
      if (result && (result as any)[errorKey]) {
        return { [errorKey]: { ...(result as any)[errorKey], message } };
      }
      return result;
    };
  }

  public get error(): string {
    if (!this.errors) return '';
    const firstKey = Object.keys(this.errors)[0];
    const err = (this.errors as any)[firstKey];
    return (err && typeof err === 'object' && 'message' in err) ? err.message : firstKey;
  }
}
