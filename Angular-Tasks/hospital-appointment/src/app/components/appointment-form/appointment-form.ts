import { Component, EventEmitter, Output, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  @Output() appointmentBooked = new EventEmitter<Appointment>();

  @ViewChild('appointmentForm') appointmentForm!: NgForm;

  @ViewChild('patientNameInput') patientNameInput: any;

  today = new Date().toISOString().split('T')[0];

  departments = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  doctors: { [key: string]: string[] } = {
    'General Medicine': ['Dr. Arjun Rao', 'Dr. Priya Sharma'],
    'Cardiology': ['Dr. Vikram Reddy', 'Dr. Ananya Das'],
    'Dermatology': ['Dr. Meera Kapoor', 'Dr. Rahul Verma'],
    'Orthopedics': ['Dr. Kiran Kumar', 'Dr. Sneha Reddy'],
    'Neurology': ['Dr. Aditya Rao', 'Dr. Nisha Patel']
  };

  availableDoctors: string[] = [];

  appointment = {
    patientName: '',
    email: '',
    phone: '',
    age: null as number | null,
    gender: '',
    department: '',
    doctorName: '',
    appointmentDate: '',
    appointmentTime: '',
    reason: '',
    termsAccepted: false
  };

  updateDoctors(): void {
    this.availableDoctors =
      this.doctors[this.appointment.department] || [];

    this.appointment.doctorName = '';
  }

  submitAppointment(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    const newAppointment: Appointment = {
      id: Date.now(),
      patientName: this.appointment.patientName,
      email: this.appointment.email,
      phone: this.appointment.phone,
      age: this.appointment.age!,
      gender: this.appointment.gender,
      department: this.appointment.department,
      doctorName: this.appointment.doctorName,
      appointmentDate: this.appointment.appointmentDate,
      appointmentTime: this.appointment.appointmentTime,
      reason: this.appointment.reason,
      status: 'Confirmed'
    };

    this.appointmentBooked.emit(newAppointment);
    this.resetAppointmentForm();
  }

  resetAppointmentForm(): void {
    this.appointment = {
      patientName: '',
      email: '',
      phone: '',
      age: null,
      gender: '',
      department: '',
      doctorName: '',
      appointmentDate: '',
      appointmentTime: '',
      reason: '',
      termsAccepted: false
    };

    this.availableDoctors = [];
    this.appointmentForm?.resetForm(this.appointment);
  }

  focusPatientName(): void {
    this.patientNameInput?.nativeElement.focus();
  }
}
