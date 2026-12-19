import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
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
    private showService: ShowService
  ) {}

  ngOnInit(): void {
    this.showId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.showId || isNaN(this.showId)) {
      this.errorMessage = 'Invalid show ID.';
      this.loading = false;
      return;
    }

    this.loadEpisodes();
    this.loadShowName();
  }

  loadEpisodes(): void {
    this.loading = true;

    this.showService.getEpisodesByShowId(this.showId).subscribe({
      next: (data) => {
        this.episodes = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load episodes. Please try again.';
        this.loading = false;
      }
    });
  }

  loadShowName(): void {
    this.showService.getShowById(this.showId).subscribe({
      next: (show) => {
        this.showName = show.name;
      }
    });
  }

  get seasons(): string[] {
    const seasonNumbers = [...new Set(
      this.episodes.map(episode => episode.season)
    )];

    return ['All', ...seasonNumbers.sort((a, b) => a - b).map(String)];
  }

  get filteredEpisodes(): Episode[] {
    if (this.selectedSeason === 'All') {
      return this.episodes;
    }

    return this.episodes.filter(
      episode => episode.season === Number(this.selectedSeason)
    );
  }

  trackByEpisodeId(index: number, episode: Episode): number {
    return episode.id;
  }
}
