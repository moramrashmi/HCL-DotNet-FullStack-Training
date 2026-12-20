import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment';
import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [CommonModule, FormsModule, AppointmentCard],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList {

  @Input() appointments: Appointment[] = [];

  @Output() cancelAppointmentEvent = new EventEmitter<number>();

  searchText = '';
  selectedDepartment = 'All';

  get departments(): string[] {
    return [
      'All',
      ...new Set(this.appointments.map(item => item.department))
    ];
  }

  get filteredAppointments(): Appointment[] {
    return this.appointments.filter(item => {
      const nameMatch = item.patientName
        .toLowerCase()
        .includes(this.searchText.toLowerCase());

      const departmentMatch =
        this.selectedDepartment === 'All' ||
        item.department === this.selectedDepartment;

      return nameMatch && departmentMatch;
    });
  }

  forwardCancellation(id: number): void {
    this.cancelAppointmentEvent.emit(id);
  }
}
