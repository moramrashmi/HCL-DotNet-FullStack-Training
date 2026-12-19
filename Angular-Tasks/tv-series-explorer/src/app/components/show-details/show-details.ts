
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Show } from '../../models/show';
import { ShowService } from '../../services/show-service';

import { GenreFormatPipe } from '../../pipes/genre-format-pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { ShowStatusPipe } from '../../pipes/show-status-pipe';
import { RatingStatusPipe } from '../../pipes/rating-status-pipe';

@Component({
  selector: 'app-show-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    GenreFormatPipe,
    RuntimeFormatPipe,
    ShowStatusPipe,
    RatingStatusPipe
  ],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css'
})
export class ShowDetails implements OnInit {

  show: Show | null = null;
  loading = true;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    const id = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!id || isNaN(id)) {
      this.errorMessage = 'Invalid show ID.';
      this.loading = false;
      this.cdr.markForCheck();
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.showService.getShowById(id).subscribe({

      next: (data) => {
        this.show = data;
        this.loading = false;

        this.cdr.markForCheck();
      },

      error: (error) => {
        console.error('Show details API error:', error);

        this.errorMessage =
          'Unable to load show details.';

        this.loading = false;

        this.cdr.markForCheck();
      }

    });
  }
}

