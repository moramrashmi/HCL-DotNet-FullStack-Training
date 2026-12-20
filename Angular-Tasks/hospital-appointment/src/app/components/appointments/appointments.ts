import { Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Appointment } from '../../models/appointment';
import { AppointmentForm } from '../appointment-form/appointment-form';
import { AppointmentList } from '../appointment-list/appointment-list';
import { AppointmentSummary } from '../appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [
    CommonModule,
    AppointmentForm,
    AppointmentList,
    AppointmentSummary
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class Appointments {

  appointments: Appointment[] = [];

  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  receiveAppointment(newAppointment: Appointment): void {
    this.appointments = [...this.appointments, newAppointment];
  }

  cancelAppointment(appointmentId: number): void {
    this.appointments = this.appointments.map(appointment =>
      appointment.id === appointmentId
        ? { ...appointment, status: 'Cancelled' }
        : appointment
    );
  }

  clearForm(): void {
    this.appointmentForm.resetAppointmentForm();
  }

  focusPatientName(): void {
    this.appointmentForm.focusPatientName();
  }

  get totalAppointments(): number {
    return this.appointments.length;
  }

  get confirmedAppointments(): number {
    return this.appointments.filter(
      appointment => appointment.status === 'Confirmed'
    ).length;
  }

  get cancelledAppointments(): number {
    return this.appointments.filter(
      appointment => appointment.status === 'Cancelled'
    ).length;
  }
}
