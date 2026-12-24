
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {

  categories = [
    { icon: '💻', name: 'Frontend Developer', jobs: '120+ Opportunities' },
    { icon: '⚙️', name: 'Backend Developer', jobs: '95+ Opportunities' },
    { icon: '🚀', name: 'Full Stack Developer', jobs: '150+ Opportunities' },
    { icon: '📊', name: 'Data Analyst', jobs: '80+ Opportunities' },
    { icon: '🧪', name: 'Software Tester', jobs: '65+ Opportunities' },
    { icon: '🎨', name: 'UI/UX Designer', jobs: '50+ Opportunities' }
  ];

  features = [
    {
      icon: '📋',
      title: 'Easy Application',
      description: 'Complete your job application through one simple online form.'
    },
    {
      icon: '🎯',
      title: 'Multiple Job Roles',
      description: 'Explore different career paths based on your interests.'
    },
    {
      icon: '📈',
      title: 'Track Applications',
      description: 'View and manage all your submitted applications in one place.'
    }
  ];
}
