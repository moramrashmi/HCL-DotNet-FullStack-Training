
import { Component } from '@angular/core';
import { NgSwitch, NgSwitchCase } from '@angular/common';

@Component({
  selector: 'app-course-details',
  imports: [NgSwitch, NgSwitchCase],
  templateUrl: './course-details.html',
  styleUrl: './course-details.css'
})

export class CourseDetails {

  allCourses = [
    { id: 1, courseName: 'Java Full Stack', duration: '6 Months', courseFee: 25000, admissionFee: 2000, totalFee: 27000, status: 'Available' },
    { id: 2, courseName: 'Python Full Stack', duration: '5 Months', courseFee: 20000, admissionFee: 1500, totalFee: 21500, status: 'Available' },
    { id: 3, courseName: 'Data Science', duration: '6 Months', courseFee: 30000, admissionFee: 2000, totalFee: 32000, status: 'Unavailable' },
    { id: 4, courseName: 'Web Development', duration: '4 Months', courseFee: 18000, admissionFee: 1000, totalFee: 19000, status: 'Available' },
    { id: 5, courseName: 'Angular', duration: '3 Months', courseFee: 15000, admissionFee: 1000, totalFee: 16000, status: 'Available' },
    { id: 6, courseName: 'React JS', duration: '3 Months', courseFee: 16000, admissionFee: 1000, totalFee: 17000, status: 'Available' },
    { id: 7, courseName: 'Machine Learning', duration: '6 Months', courseFee: 28000, admissionFee: 2000, totalFee: 30000, status: 'Unavailable' },
    { id: 8, courseName: 'Cyber Security', duration: '5 Months', courseFee: 22000, admissionFee: 1500, totalFee: 23500, status: 'Available' },
    { id: 9, courseName: 'Cloud Computing', duration: '4 Months', courseFee: 24000, admissionFee: 1500, totalFee: 25500, status: 'Available' },
    { id: 10, courseName: 'UI/UX Design', duration: '3 Months', courseFee: 14000, admissionFee: 1000, totalFee: 15000, status: 'Available' }
  ];

}
