
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const passwordStrengthValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {

  const password = String(control.value ?? '');

  if (!password) return null;

  const errors: ValidationErrors = {};

  if (password.length < 6) {
    errors['minLength'] = 'Password must contain at least 6 characters.';
  }

  if (!/[A-Z]/.test(password)) {
    errors['uppercase'] = 'Password must contain an uppercase letter.';
  }

  if (!/[a-z]/.test(password)) {
    errors['lowercase'] = 'Password must contain a lowercase letter.';
  }

  if (!/[0-9]/.test(password)) {
    errors['number'] = 'Password must contain a number.';
  }

  if (!/[!@#$%^&*(),.?":{}|<>_\-+=/[\]\\;]/.test(password)) {
    errors['specialCharacter'] = 'Password must contain a special character.';
  }

  if (/\s/.test(password)) {
    errors['whitespace'] = 'Password must not contain spaces.';
  }

  return Object.keys(errors).length ? errors : null;
};
