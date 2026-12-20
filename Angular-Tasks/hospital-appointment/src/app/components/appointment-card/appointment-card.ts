import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './appointment-card.html',
  styleUrl: './appointment-card.css'
})
export class AppointmentCard {

  @Input({ required: true }) appointment!: Appointment;

  @Output() cancelAppointmentEvent = new EventEmitter<number>();

  cancelAppointment(): void {
    this.cancelAppointmentEvent.emit(this.appointment.id);
  }
}
