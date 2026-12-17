import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Auth } from '../services/auth';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
  styleUrl: './employee-dashboard.css'
})
export class EmployeeDashboard {

  constructor(public auth: Auth) {}

  tasks = [
    { id: 1, title: 'Complete Angular Project', status: 'In Progress' },
    { id: 2, title: 'Prepare Documentation', status: 'Pending' },
    { id: 3, title: 'Submit Weekly Report', status: 'Completed' },
    { id: 4, title: 'Attend Team Meeting', status: 'Completed' }
  ];

}
