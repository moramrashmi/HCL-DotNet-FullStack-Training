
import { Directive, ElementRef, HostListener, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appMovieHighlight]',
  standalone: true
})
export class MovieHighlight {
  private isSelected = false;

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) {}

  @HostListener('click')
  onClick(): void {
    this.isSelected = !this.isSelected;

    if (this.isSelected) {
      this.renderer.setStyle(
        this.element.nativeElement,
        'backgroundColor',
        '#fff3cd'
      );

      this.renderer.setStyle(
        this.element.nativeElement,
        'border',
        '3px solid #ffc107'
      );
    } else {
      this.renderer.removeStyle(
        this.element.nativeElement,
        'backgroundColor'
      );

      this.renderer.removeStyle(
        this.element.nativeElement,
        'border'
      );
    }
  }
}
