
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const usernameValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {

  const username = String(control.value ?? '');

  if (!username) return null;

  const valid = /^[A-Za-z][A-Za-z0-9_]*$/.test(username);

  return valid
    ? null
    : {
        username:
          'Username must start with a letter and contain only letters, numbers, or underscores.'
      };
};

