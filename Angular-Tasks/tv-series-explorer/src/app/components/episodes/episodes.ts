
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Episode } from '../../models/show';
import { ShowService } from '../../services/show-service';

import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    ShortDescriptionPipe,
    RuntimeFormatPipe
  ],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css'
})
export class Episodes implements OnInit {

  episodes: Episode[] = [];

  showId = 0;
  showName = '';

  selectedSeason = 'All';

  loading = true;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    this.showId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!this.showId || isNaN(this.showId)) {
      this.errorMessage = 'Invalid show ID.';
      this.loading = false;
      this.cdr.markForCheck();
      return;
    }

    this.loadEpisodes();
    this.loadShowName();
  }

  // Load episodes
  loadEpisodes(): void {

    this.loading = true;
    this.errorMessage = '';

    this.showService.getEpisodesByShowId(this.showId).subscribe({

      next: (data) => {
        this.episodes = data;
        this.loading = false;

        this.cdr.markForCheck();
      },

      error: (error) => {
        console.error('Episodes API error:', error);

        this.errorMessage =
          'Unable to load episodes. Please try again.';

        this.loading = false;

        this.cdr.markForCheck();
      }

    });
  }

  // Load selected show name
  loadShowName(): void {

    this.showService.getShowById(this.showId).subscribe({

      next: (show) => {
        this.showName = show.name;
        this.cdr.markForCheck();
      },

      error: (error) => {
        console.error('Show name error:', error);
      }

    });
  }

  // Get available seasons
  get seasons(): string[] {

    const seasonNumbers = [
      ...new Set(
        this.episodes.map(episode => episode.season)
      )
    ];

    return [
      'All',
      ...seasonNumbers
        .sort((a, b) => a - b)
        .map(String)
    ];
  }

  // Filter episodes by season
  get filteredEpisodes(): Episode[] {

    if (this.selectedSeason === 'All') {
      return this.episodes;
    }

    return this.episodes.filter(
      episode =>
        episode.season === Number(this.selectedSeason)
    );
  }

  // Track episodes by ID
  trackByEpisodeId(
    index: number,
    episode: Episode
  ): number {
    return episode.id;
  }

}
