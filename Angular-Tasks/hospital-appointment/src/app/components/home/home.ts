import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {

  hospitalName = 'MediCare+ Hospital';

  tagline = 'Your Health, Our Priority';

  description =
    'Experience compassionate healthcare with expert doctors, modern facilities and personalised medical care.';

  hospitalImage =
    'https://images.unsplash.com/photo-1586773860418-d37222d8fce3?w=1000';

  constructor(private router: Router) {}

  bookAppointment(): void {
    this.router.navigate(['/appointments']);
  }
}
