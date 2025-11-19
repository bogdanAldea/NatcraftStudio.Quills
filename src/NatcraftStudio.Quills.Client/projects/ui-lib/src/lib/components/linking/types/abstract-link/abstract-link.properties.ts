export interface Property<T> {
  readonly isRequired: boolean;
  readonly value?: T;
}