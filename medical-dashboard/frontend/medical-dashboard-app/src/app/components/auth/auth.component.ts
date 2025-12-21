import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-auth',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './auth.component.html',
  styleUrls: ['./auth.component.css']
})
export class AuthComponent {
  isLogin = true;
  authForm: FormGroup;
  loading = false;
  error = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.authForm = this.createForm();
  }

  createForm(): FormGroup {
    if (this.isLogin) {
      return this.fb.group({
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(6)]]
      });
    } else {
      return this.fb.group({
        fullName: ['', [Validators.required]],
        email: ['', [Validators.required, Validators.email]],
        gender: ['', [Validators.required]],
        phoneNumber: ['', [Validators.required]],
        password: ['', [Validators.required, Validators.minLength(6)]]
      });
    }
  }

  toggleMode(): void {
    this.isLogin = !this.isLogin;
    this.authForm = this.createForm();
    this.error = '';
  }

  onSubmit(): void {
    console.log('[DEBUG] Form submission started');
    debugger; // Browser will pause here
    console.log('[DEBUG] Form valid:', this.authForm.valid);
    console.log('[DEBUG] Form values:', this.authForm.value);
    
    if (this.authForm.valid) {
      this.loading = true;
      this.error = '';
      
      console.log('[DEBUG] Is login mode:', this.isLogin);

      if (this.isLogin) {
        console.log('[DEBUG] Calling login service');
        this.authService.login(this.authForm.value).subscribe({
          next: (response) => {
            console.log('[DEBUG] Login success response:', response);
            this.authService.setCurrentUser(response.user);
            this.router.navigate(['/dashboard']);
            this.loading = false;
          },
          error: (error) => {
            console.error('[DEBUG] Login error:', error);
            this.error = error.error?.message || 'Login failed';
            this.loading = false;
          }
        });
      } else {
        console.log('[DEBUG] Calling signup service');
        this.authService.signUp(this.authForm.value).subscribe({
          next: (response) => {
            console.log('[DEBUG] Signup success response:', response);
            this.authService.setCurrentUser(response.user);
            this.router.navigate(['/dashboard']);
            this.loading = false;
          },
          error: (error) => {
            console.error('[DEBUG] Signup error:', error);
            this.error = error.error?.message || 'Sign up failed';
            this.loading = false;
          }
        });
      }
    } else {
      console.log('[DEBUG] Form is invalid:', this.authForm.errors);
    }
  }
}