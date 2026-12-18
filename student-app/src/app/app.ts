
import { Component } from '@angular/core';
import { Students } from './pages/students/students';
import { StudentList } from './pages/student-list/student-list';
import { CourseDetails } from './pages/course-details/course-details';
import { EmployeeList } from './pages/pages/employee-list/employee-list';

@Component({
  selector: 'app-root',
  imports: [
    Students,
    StudentList,
    CourseDetails,
    EmployeeList
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App {
  name = "Home";
}
