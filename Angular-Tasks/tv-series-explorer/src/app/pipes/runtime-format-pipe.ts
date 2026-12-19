
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'runtimeFormat',
  standalone: true
})
export class RuntimeFormatPipe implements PipeTransform {

  transform(minutes: number | null): string {
    if (minutes === null || minutes === undefined || minutes <= 0) {
      return 'Runtime unavailable';
    }

    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;

    if (hours === 0) {
      return `${minutes} mins`;
    }

    if (remainingMinutes === 0) {
      return `${hours} ${hours === 1 ? 'hr' : 'hrs'}`;
    }

    return `${hours} ${hours === 1 ? 'hr' : 'hrs'} ${remainingMinutes} mins`;
  }
}
