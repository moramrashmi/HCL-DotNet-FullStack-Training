
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Movie } from '../models/movie';
import { MovieCard } from '../movie-card/movie-card';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule, FormsModule, MovieCard],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {

  selectedLanguage = 'All';
  selectedStatus = 'All';
  selectedShowTime = '10:00 AM';
  selectedMovie: Movie | null = null;

  showTimings = [
    '10:00 AM',
    '1:00 PM',
    '4:00 PM',
    '7:00 PM',
    '10:00 PM'
  ];

  movies: Movie[] = [
    {
      id: 1,
      name: 'Pushpa 2',
      poster: 'https://picsum.photos/seed/pushpa/400/600',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'Pushpa Raj faces new challenges as he expands his sandalwood empire.',
      releaseDate: '2024-12-05',
      duration: 200,
      ticketPrice: 300,
      discount: 20,
      rating: 8.5,
      availableSeats: 45,
      status: 'Now Showing'
    },
    {
      id: 2,
      name: 'Kalki 2898 AD',
      poster: 'https://picsum.photos/seed/kalki/400/600',
      language: 'Telugu',
      genre: 'Sci-Fi Action',
      description: 'A futuristic story inspired by Indian mythology and the battle between good and evil.',
      releaseDate: '2024-06-27',
      duration: 181,
      ticketPrice: 250,
      discount: 10,
      rating: 8.0,
      availableSeats: 60,
      status: 'Now Showing'
    },
    {
      id: 3,
      name: 'Devara',
      poster: 'https://picsum.photos/seed/devara/400/600',
      language: 'Telugu',
      genre: 'Action Thriller',
      description: 'A fearless man protects his people and fights against dangerous enemies.',
      releaseDate: '2024-09-27',
      duration: 178,
      ticketPrice: 220,
      discount: 15,
      rating: 7.2,
      availableSeats: 0,
      status: 'Housefull'
    },
    {
      id: 4,
      name: 'Leo',
      poster: 'https://picsum.photos/seed/leo/400/600',
      language: 'Tamil',
      genre: 'Action Thriller',
      description: 'A quiet cafe owner gets pulled into a dangerous world connected to his past.',
      releaseDate: '2023-10-19',
      duration: 164,
      ticketPrice: 200,
      discount: 5,
      rating: 7.8,
      availableSeats: 35,
      status: 'Now Showing'
    },
    {
      id: 5,
      name: 'Jawan',
      poster: 'https://picsum.photos/seed/jawan/400/600',
      language: 'Hindi',
      genre: 'Action Drama',
      description: 'A man takes responsibility for correcting social problems through a mission.',
      releaseDate: '2023-09-07',
      duration: 169,
      ticketPrice: 280,
      discount: 25,
      rating: 8.2,
      availableSeats: 25,
      status: 'Now Showing'
    },
    {
      id: 6,
      name: 'Manjummel Boys',
      poster: 'https://picsum.photos/seed/manjummel/400/600',
      language: 'Malayalam',
      genre: 'Adventure Thriller',
      description: 'A group of friends experience an unforgettable adventure during their trip.',
      releaseDate: '2024-02-22',
      duration: 135,
      ticketPrice: 180,
      discount: 10,
      rating: 8.6,
      availableSeats: 50,
      status: 'Now Showing'
    },
    {
      id: 7,
      name: 'Game Changer',
      poster: 'https://picsum.photos/seed/gamechanger/400/600',
      language: 'Telugu',
      genre: 'Political Action',
      description: 'An honest officer fights corruption and works towards bringing political change.',
      releaseDate: '2027-01-10',
      duration: 165,
      ticketPrice: 300,
      discount: 0,
      rating: 8.1,
      availableSeats: 100,
      status: 'Coming Soon'
    },
    {
      id: 8,
      name: 'Vikram',
      poster: 'https://picsum.photos/seed/vikram/400/600',
      language: 'Tamil',
      genre: 'Action Thriller',
      description: 'A special investigation team uncovers a dangerous criminal network.',
      releaseDate: '2022-06-03',
      duration: 175,
      ticketPrice: 250,
      discount: 20,
      rating: 4.5,
      availableSeats: 0,
      status: 'Housefull'
    }
  ];

  get languages(): string[] {
    return ['All', ...new Set(this.movies.map(movie => movie.language))];
  }

  get filteredMovies(): Movie[] {
    return this.movies.filter(movie => {
      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return languageMatch && statusMatch;
    });
  }

  bookTicket(movieId: number): void {
    const movie = this.movies.find(m => m.id === movieId);

    if (movie && movie.status === 'Now Showing' && movie.availableSeats > 0) {
      movie.availableSeats--;

      if (movie.availableSeats === 0) {
        movie.status = 'Housefull';
      }

      this.selectedMovie = { ...movie };
      alert(`Ticket booked successfully for ${movie.name}!`);
    }
  }
}
