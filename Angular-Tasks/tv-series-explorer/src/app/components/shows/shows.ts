
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Show } from '../../models/show';
import { ShowService } from '../../services/show-service';
import { ShowCard } from '../show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [CommonModule, FormsModule, ShowCard],
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class Shows implements OnInit {

  allShows: Show[] = [];

  searchText = '';
  selectedGenre = 'All';
  selectedLanguage = 'All';
  selectedRating = 'All';
  selectedStatus = 'All';

  loading = false;
  errorMessage = '';

  constructor(
    private showService: ShowService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadShows();
  }

  loadShows(): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getAllShows().subscribe({
      next: data => {
        this.allShows = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: error => {
        console.error(error);
        this.errorMessage = 'Unable to load shows. Please try again.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  onSearchChange(value: string): void {
    this.searchText = value;

    if (!value.trim()) {
      this.resetFilters();
      this.loadShows();
      return;
    }

    this.loading = true;

    this.showService.searchShows(value).subscribe({
      next: data => {
        this.allShows = data;
        this.resetFilters();
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: error => {
        console.error(error);
        this.errorMessage = 'Search failed. Please try again.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  resetFilters(): void {
    this.selectedGenre = 'All';
    this.selectedLanguage = 'All';
    this.selectedRating = 'All';
    this.selectedStatus = 'All';
  }

  get genres(): string[] {
    return ['All', ...new Set(
      this.allShows.flatMap(show => show.genres)
    )].sort((a, b) => a === 'All' ? -1 : b === 'All' ? 1 : a.localeCompare(b));
  }

  get languages(): string[] {
    return ['All', ...new Set(
      this.allShows.map(show => show.language).filter(
        (language): language is string => !!language
      )
    )].sort((a, b) => a === 'All' ? -1 : b === 'All' ? 1 : a.localeCompare(b));
  }

  get statuses(): string[] {
    return ['All', ...new Set(
      this.allShows.map(show => show.status).filter(Boolean)
    )].sort((a, b) => a === 'All' ? -1 : b === 'All' ? 1 : a.localeCompare(b));
  }

  get filteredShows(): Show[] {
    return this.allShows.filter(show => {
      const genreMatch =
        this.selectedGenre === 'All' ||
        show.genres.includes(this.selectedGenre);

      const languageMatch =
        this.selectedLanguage === 'All' ||
        show.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        show.status === this.selectedStatus;

      const rating = show.rating?.average ?? 0;

      const ratingMatch =
        this.selectedRating === 'All' ||
        rating >= Number(this.selectedRating);

      return genreMatch && languageMatch &&
             statusMatch && ratingMatch;
    });
  }

  trackByShowId(index: number, show: Show): number {
    return show.id;
  }
}
