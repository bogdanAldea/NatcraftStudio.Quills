import { ValidationErrors } from "@angular/forms";

export class ControlErrorHandler {
    private _errors: ValidationErrors | null = null;

    get errors(): ValidationErrors | null {
        return this._errors;
    }

    get all(): string[] {
        if (!this._errors) return [];
        
        return Object.values(this._errors)
            .map(value => this._map(value))
            .filter(Boolean);
    }

    get first(): string {
        if (!this._errors) return '';
        
        for (const k of Object.keys(this._errors)) {
            const v = this._errors[k];
            if (v && typeof v === 'object' && 'message' in v) return String((v as any).message ?? '');
        }

        return '';
    }

    set errors(errors: ValidationErrors) {
        this._errors = errors;
    }

    setMessage(key: string, message: string): void {
        const current = this._errors ?? {};
        this._errors = { ...current, [key]: { ...(current[key] ?? {}), message } };
    }

    clear(key: string): void {
        if (!this._errors) return;
        const { [key]: _, ...rest } = this._errors;
        this._errors = Object.keys(rest).length ? rest : null;
    }

    private _map(value: any) {
        return (value && typeof value === 'object' && 'message' in value ? String((value as any).message) : '')
    }
}