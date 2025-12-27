import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../Services/auth-service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './login.html'
})
export class Login {
  loginData = { username: '', password: '' };

  constructor(private authService: AuthService, private router: Router) {}

  onLogin() {
    this.authService.login(this.loginData).subscribe({
      next: (response) => {
        const roles = this.authService.getRoles();
        
        if (roles.includes('Admin')) {
          this.router.navigate(['/admin-dashboard']);
        } 
        else if (roles.includes('HR')) {
          this.router.navigate(['/hr-portal']);
        } 
        else {
          this.router.navigate(['/welcome']);
        }
      },
      error: (err) => {
        console.error(err);
        alert('Login failed. Please check your credentials.');
      }
    });
  }
}