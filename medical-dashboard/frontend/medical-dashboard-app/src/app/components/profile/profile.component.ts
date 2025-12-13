import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css']
})
export class ProfileComponent implements OnInit {
  @Input() user: User | null = null;
  @Output() profileUpdated = new EventEmitter<User>();

  profileForm: FormGroup;
  loading = false;
  message = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService
  ) {
    this.profileForm = this.fb.group({
      fullName: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      gender: ['', [Validators.required]],
      phoneNumber: ['', [Validators.required]]
    });
  }

  ngOnInit(): void {
    if (this.user) {
      this.profileForm.patchValue({
        fullName: this.user.fullName,
        email: this.user.email,
        gender: this.user.gender,
        phoneNumber: this.user.phoneNumber
      });
    }
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      // Handle profile image upload
      console.log('Profile image selected:', file);
    }
  }

  onSave(): void {
    if (this.profileForm.valid) {
      this.loading = true;
      this.authService.updateProfile(this.profileForm.value).subscribe({
        next: (response) => {
          this.message = 'Profile updated successfully!';
          this.profileUpdated.emit(response.user);
          this.loading = false;
          setTimeout(() => this.message = '', 3000);
        },
        error: (error) => {
          this.message = 'Error updating profile';
          this.loading = false;
          setTimeout(() => this.message = '', 3000);
        }
      });
    }
  }
}