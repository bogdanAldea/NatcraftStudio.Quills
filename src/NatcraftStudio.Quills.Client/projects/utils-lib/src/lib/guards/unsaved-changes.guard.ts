// unsaved-changes.guard.ts
import { CanDeactivateFn } from '@angular/router';

export const unsavedChangesGuard: CanDeactivateFn<{ hasUnsavedChanges: () => boolean }> =
  (cmp) => {
    if (!cmp?.hasUnsavedChanges()) return true;
    return confirm('You have unsaved changes. Leave this page and discard them?');
  };
