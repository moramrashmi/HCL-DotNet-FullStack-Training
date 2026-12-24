
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { ApplicationService } from '../../services/application';
import { JobApplication } from '../../models/job-application';

@Component({
  selector: 'app-applications',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './applications.html',
  styleUrl: './applications.css'
})
export class Applications implements OnInit {

  applications: JobApplication[] = [];
  searchTerm = '';
  selectedRole = '';

  constructor(
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.applications =
      this.applicationService.getAllApplications();
  }

  get filteredApplications(): JobApplication[] {
    return this.applications.filter(application => {

      const matchesName =
        application.personalInformation.fullName
          .toLowerCase()
          .includes(this.searchTerm.toLowerCase());

      const matchesRole =
        !this.selectedRole ||
        application.professionalInformation.jobRole === this.selectedRole;

      return matchesName && matchesRole;
    });
  }

  deleteApplication(id: number): void {
    const confirmed = confirm(
      'Are you sure you want to delete this application?'
    );

    if (confirmed) {
      this.applicationService.deleteApplication(id);
      this.loadApplications();
    }
  }
}
