import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [],
  templateUrl: './footer.html',
  styleUrl: './footer.css'
})
export class Footer {
  hospitalName = 'MediCare+ Hospital';
  contactNumber = '+91 98765 43210';
  email = 'care@medicareplus.com';
}
