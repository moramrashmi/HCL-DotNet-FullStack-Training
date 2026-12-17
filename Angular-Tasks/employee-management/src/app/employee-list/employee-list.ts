import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})
export class EmployeeList {

  employees = [
    { id: 101, name: 'Rahul', department: 'Development', salary: 35000 },
    { id: 102, name: 'Priya', department: 'Testing', salary: 30000 },
    { id: 103, name: 'Arjun', department: 'HR', salary: 32000 },
    { id: 104, name: 'Sneha', department: 'Design', salary: 28000 },
    { id: 105, name: 'Kiran', department: 'Finance', salary: 40000 }
  ];

}
