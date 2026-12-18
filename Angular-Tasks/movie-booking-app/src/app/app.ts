
import { Component } from '@angular/core';
import { Header } from './header/header';
import { Footer } from './footer/footer';
import { Movies } from './movies/movies';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Header, Footer, Movies],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
