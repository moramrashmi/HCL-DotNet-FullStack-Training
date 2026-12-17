import { Injectable } from '@angular/core';

export interface User {
  email: string;
  role: 'ADMIN' | 'EMPLOYEE';
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private credentials = [
    {
      email: 'admin@gmail.com',
      password: 'Admin@123',
      role: 'ADMIN' as const,
      name: 'Admin'
    },
    {
      email: 'employee@gmail.com',
      password: 'Employee@123',
      role: 'EMPLOYEE' as const,
      name: 'Employee'
    }
  ];

  login(email: string, password: string): User | null {

    const user = this.credentials.find(
      u => u.email === email && u.password === password
    );

    if (!user) {
      return null;
    }

    const loggedInUser: User = {
      email: user.email,
      role: user.role,
      name: user.name
    };

    localStorage.setItem(
      'loggedInUser',
      JSON.stringify(loggedInUser)
    );

    return loggedInUser;
  }

  get currentUser(): User | null {
    const data = localStorage.getItem('loggedInUser');

    return data ? JSON.parse(data) as User : null;
  }

  isLoggedIn(): boolean {
    return this.currentUser !== null;
  }

  hasRole(role: string): boolean {
    return this.currentUser?.role === role;
  }

  logout(): void {
    localStorage.removeItem('loggedInUser');
  }
}
