
import { Injectable } from '@angular/core';
import { JobApplication } from '../models/job-application';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  private applications: JobApplication[] = [];
  private nextId = 1;

  // Add new application
  addApplication(
    application: Omit<JobApplication, 'id' | 'submittedAt'>
  ): void {

    const newApplication: JobApplication = {
      ...application,
      id: this.nextId++,
      submittedAt: new Date().toISOString()
    };

    this.applications.push(newApplication);
  }

  // Get all applications
  getAllApplications(): JobApplication[] {
    return [...this.applications];
  }

  // Get application by ID
  getApplicationById(id: number): JobApplication | undefined {
    return this.applications.find(
      application => application.id === id
    );
  }

  // Delete application
  deleteApplication(id: number): void {
    this.applications = this.applications.filter(
      application => application.id !== id
    );
  }

  // Get total applications
  getTotalApplications(): number {
    return this.applications.length;
  }
}
