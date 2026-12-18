import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  userDetails={
    username:"",
    password:"",
    role:""
  }
  handleSubmit()
  {
    alert("login successfulll");
    console.log(this.userDetails);
    localStorage.setItem("token","ggdavas");
    localStorage.setItem("role",this.userDetails.role);
  }
}
