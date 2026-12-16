import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { StudentCard } from '../student-card/student-card';

@Component({
  selector: 'app-students',
  imports: [StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {

  constructor(private route: ActivatedRoute) {}

  students = [
    { id: 101, name: 'Rahul', rollNo: 'CSE101', department: 'CSE', image: 'https://placehold.co/120x120?text=Rahul' },
    { id: 102, name: 'Priya', rollNo: 'ECE102', department: 'ECE', image: 'https://placehold.co/120x120?text=Priya' },
    { id: 103, name: 'Arjun', rollNo: 'IT103', department: 'IT', image: 'https://placehold.co/120x120?text=Arjun' },
    { id: 104, name: 'Sneha', rollNo: 'CSE104', department: 'CSE', image: 'https://placehold.co/120x120?text=Sneha' },
    { id: 105, name: 'Kiran', rollNo: 'ECE105', department: 'ECE', image: 'https://placehold.co/120x120?text=Kiran' },
    { id: 106, name: 'Anjali', rollNo: 'IT106', department: 'IT', image: 'https://placehold.co/120x120?text=Anjali' }
  ];

  filteredStudents = this.students;

  ngOnInit() {
    this.route.queryParamMap.subscribe(params => {
      const department = params.get('department');

      this.filteredStudents = department
        ? this.students.filter(student => student.department === department)
        : this.students;
    });
  }
}
