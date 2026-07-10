import { CanDeactivateFn } from '@angular/router';

export interface CanLeaveWithUnsavedChanges {
  hasUnsavedChanges(): boolean;
}

export const unsavedChangesGuard: CanDeactivateFn<CanLeaveWithUnsavedChanges> = component => {
  if (!component.hasUnsavedChanges()) {
    return true;
  }

  return window.confirm('You have unsaved product changes. Leave this page?');
};
