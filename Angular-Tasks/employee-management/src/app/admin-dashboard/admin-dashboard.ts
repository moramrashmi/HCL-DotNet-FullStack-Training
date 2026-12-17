import { Component } from '@angular/core';
import { EmployeeList } from '../employee-list/employee-list';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [EmployeeList],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {

  totalEmployees = 5;

}
