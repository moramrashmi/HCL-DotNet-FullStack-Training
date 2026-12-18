
import { Component } from '@angular/core';
import { NgSwitch, NgSwitchCase } from '@angular/common';

@Component({
  selector: 'app-student-list',
  imports: [NgSwitch, NgSwitchCase],
  templateUrl: './student-list.html',
  styleUrl: './student-list.css'
})

export class StudentList {

  allStudent = [
    { id: 1, name: 'Rashmi', email: 'rashmi@gmail.com', rollNo: '101', phoneNo: '9876543210', result: 'Pass' },
    { id: 2, name: 'Jayasree', email: 'jaya@gmail.com', rollNo: '102', phoneNo: '9876543211', result: 'Fail' },
    { id: 3, name: 'Mani', email: 'mani@gmail.com', rollNo: '103', phoneNo: '9876543212', result: 'Pass' },
    { id: 4, name: 'Rohi', email: 'rohi@gmail.com', rollNo: '104', phoneNo: '9876543213', result: 'Fail' },
    { id: 5, name: 'Akhil', email: 'akhil@gmail.com', rollNo: '105', phoneNo: '9876543214', result: 'Pass' },
    { id: 6, name: 'Priya', email: 'priya@gmail.com', rollNo: '106', phoneNo: '9876543215', result: 'Pass' },
    { id: 7, name: 'Kiran', email: 'kiran@gmail.com', rollNo: '107', phoneNo: '9876543216', result: 'Fail' },
    { id: 8, name: 'Sravani', email: 'sravani@gmail.com', rollNo: '108', phoneNo: '9876543217', result: 'Pass' },
    { id: 9, name: 'Teja', email: 'teja@gmail.com', rollNo: '109', phoneNo: '9876543218', result: 'Pass' },
    { id: 10, name: 'Divya', email: 'divya@gmail.com', rollNo: '110', phoneNo: '9876543219', result: 'Fail' }
  ];

}
