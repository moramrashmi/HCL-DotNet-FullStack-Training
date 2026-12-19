
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { Show, Episode, ShowSearchResult } from '../models/show';

@Injectable({
  providedIn: 'root'
})
export class ShowService {

  private readonly baseUrl = 'https://api.tvmaze.com';

  constructor(private http: HttpClient) {}

  // Fetch all TV shows
  getAllShows(): Observable<Show[]> {
    return this.http.get<Show[]>(
      `${this.baseUrl}/shows?page=0`
    );
  }

  // Fetch individual show details
  getShowById(id: number): Observable<Show> {
    return this.http.get<Show>(
      `${this.baseUrl}/shows/${id}`
    );
  }

  // Search TV shows by name
  searchShows(name: string): Observable<Show[]> {
    return this.http
      .get<ShowSearchResult[]>(
        `${this.baseUrl}/search/shows?q=${encodeURIComponent(name)}`
      )
      .pipe(
        map(results => results.map(item => item.show))
      );
  }

  // Fetch episodes of a selected show
  getEpisodesByShowId(id: number): Observable<Episode[]> {
    return this.http.get<Episode[]>(
      `${this.baseUrl}/shows/${id}/episodes`
    );
  }
}
