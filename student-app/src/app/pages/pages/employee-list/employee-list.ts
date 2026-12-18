
import { Component } from '@angular/core';
import { EmployeeModel } from '../../../model/model/employee-model';
import { HighLight } from '../../../directives/high-light';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-employee-list',
  imports: [HighLight, FormsModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})

export class EmployeeList {

  allEmployee: EmployeeModel[] = [
    new EmployeeModel(1, 'Rashmi', '2 Years', 'Vijayawada', 'TCS', 35000),
    new EmployeeModel(2, 'Jayasree', '3 Years', 'Hyderabad', 'Infosys', 45000),
    new EmployeeModel(3, 'Mani', '1 Year', 'Chennai', 'Wipro', 30000),
    new EmployeeModel(4, 'Rohi', '4 Years', 'Bengaluru', 'HCL', 50000),
    new EmployeeModel(5, 'Akhil', '2 Years', 'Guntur', 'Accenture', 40000),
    new EmployeeModel(6, 'Priya', '3 Years', 'Hyderabad', 'Cognizant', 42000),
    new EmployeeModel(7, 'Kiran', '1 Year', 'Vijayawada', 'Tech Mahindra', 28000),
    new EmployeeModel(8, 'Sravani', '5 Years', 'Chennai', 'Capgemini', 55000),
    new EmployeeModel(9, 'Teja', '2 Years', 'Bengaluru', 'IBM', 38000),
    new EmployeeModel(10, 'Divya', '3 Years', 'Hyderabad', 'Deloitte', 48000)
  ];

  selectedEmployee: EmployeeModel | null = null;
  editEmployeeData: EmployeeModel | null = null;

  viewDetails(employee: EmployeeModel) {
    this.selectedEmployee = employee;
    this.editEmployeeData = null;
  }

  editEmployee(employee: EmployeeModel) {
    this.editEmployeeData = new EmployeeModel(
      employee.id,
      employee.name,
      employee.experience,
      employee.address,
      employee.companyDetails,
      employee.salary
    );
    this.selectedEmployee = null;
  }

  updateEmployee() {
    if (this.editEmployeeData) {
      const index = this.allEmployee.findIndex(
        emp => emp.id === this.editEmployeeData!.id
      );

      if (index !== -1) {
        this.allEmployee[index] = this.editEmployeeData;
      }

      this.editEmployeeData = null;
    }
  }

  closeDetails() {
    this.selectedEmployee = null;
    this.editEmployeeData = null;
  }

}
