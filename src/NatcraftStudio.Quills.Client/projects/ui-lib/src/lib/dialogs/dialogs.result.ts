export enum DialogResultCode {
    Confirm,
    Cancel
}

export interface DialogResult<T> {
    code: DialogResultCode;
    value: T
}