
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function emailDomainValidator(
  allowedDomains: string[]
): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const email = String(control.value ?? '');

    if (!email) return null;

    const domain = email.split('@')[1]?.toLowerCase();

    if (!domain || !allowedDomains.includes(domain)) {
      return {
        emailDomain:
          'Please enter an email with an allowed domain.'
      };
    }

    return null;
  };
}
