
export class EmployeeModel {
  id: number;
  name: string;
  experience: string;
  address: string;
  companyDetails: string;
  salary: number;

  constructor(
    id: number,
    name: string,
    experience: string,
    address: string,
    companyDetails: string,
    salary: number
  ) {
    this.id = id;
    this.name = name;
    this.experience = experience;
    this.address = address;
    this.companyDetails = companyDetails;
    this.salary = salary;
  }
}
