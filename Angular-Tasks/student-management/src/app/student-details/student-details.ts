import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-student-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './student-details.html',
  styleUrl: './student-details.css'
})
export class StudentDetails implements OnInit {

  student: any;

  students = [
    { id: 101, name: 'Rahul', rollNo: 'CSE101', department: 'CSE', year: '3rd Year' },
    { id: 102, name: 'Priya', rollNo: 'ECE102', department: 'ECE', year: '3rd Year' },
    { id: 103, name: 'Arjun', rollNo: 'IT103', department: 'IT', year: '3rd Year' },
    { id: 104, name: 'Sneha', rollNo: 'CSE104', department: 'CSE', year: '3rd Year' },
    { id: 105, name: 'Kiran', rollNo: 'ECE105', department: 'ECE', year: '3rd Year' },
    { id: 106, name: 'Anjali', rollNo: 'IT106', department: 'IT', year: '3rd Year' }
  ];

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.student = this.students.find(s => s.id === id);
  }
}
