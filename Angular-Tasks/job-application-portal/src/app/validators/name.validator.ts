
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const nameValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {

  const value = String(control.value ?? '');

  if (!value.trim() || !/^[A-Za-z ]+$/.test(value)) {
    return {
      nameValidator:
        'Name must contain only alphabetic characters and spaces.'
    };
  }

  return null;
};
