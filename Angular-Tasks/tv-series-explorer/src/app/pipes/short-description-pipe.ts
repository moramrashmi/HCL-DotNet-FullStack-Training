
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true
})
export class ShortDescriptionPipe implements PipeTransform {

  transform(description: string | null, limit: number = 120): string {
    if (!description) {
      return 'No description available.';
    }

    const plainText = description
      .replace(/<[^>]*>/g, '')
      .replace(/&nbsp;/g, ' ')
      .replace(/&amp;/g, '&')
      .trim();

    if (plainText.length <= limit) {
      return plainText;
    }

    return plainText.substring(0, limit).trim() + '...';
  }
}
