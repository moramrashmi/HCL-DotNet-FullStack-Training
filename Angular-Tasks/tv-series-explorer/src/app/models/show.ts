
export interface ShowImage {
  medium: string | null;
  original: string | null;
}

export interface ShowRating {
  average: number | null;
}

export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  status: string;
  runtime: number | null;
  premiered: string | null;
  officialSite: string | null;
  summary: string | null;
  image: ShowImage | null;
  rating: ShowRating;

  network?: {
    name: string;
  } | null;

  webChannel?: {
    name: string;
  } | null;
}

export interface Episode {
  id: number;
  name: string;
  season: number;
  number: number | null;
  runtime: number | null;
  airdate: string | null;
  summary: string | null;
  image: ShowImage | null;
}

export interface ShowSearchResult {
  score: number;
  show: Show;
}
