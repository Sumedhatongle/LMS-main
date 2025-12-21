import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { FileService } from '../../services/file.service';
import { User, MedicalFile } from '../../models/user.model';
import { ProfileComponent } from '../profile/profile.component';
import { FileUploadComponent } from '../file-upload/file-upload.component';
import { FileListComponent } from '../file-list/file-list.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, ProfileComponent, FileUploadComponent, FileListComponent],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  currentUser: User | null = null;
  medicalFiles: MedicalFile[] = [];

  constructor(
    private authService: AuthService,
    private fileService: FileService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Get current user from service
    this.currentUser = this.authService.getCurrentUser();
    
    // If no user, redirect to auth
    if (!this.currentUser) {
      this.router.navigate(['/auth']);
      return;
    }
    
    // Fetch fresh user data from API
    this.refreshUserData();
    this.loadFiles();
  }
  
  refreshUserData(): void {
    // Fetch latest user data from profile endpoint
    fetch('http://localhost:5219/api/auth/profile')
      .then(response => response.json())
      .then(data => {
        if (data.user) {
          // Update current user with fresh data
          this.currentUser = {
            id: data.user.id,
            fullName: data.user.fullName,
            email: data.user.email,
            gender: data.user.gender,
            phoneNumber: data.user.phoneNumber,
            profilePicture: data.user.profilePicture
          };
          // Update in auth service too
          this.authService.setCurrentUser(this.currentUser);
        }
      })
      .catch(error => {
        console.error('Error fetching user data:', error);
      });
  }

  loadFiles(): void {
    this.fileService.getFiles().subscribe({
      next: (files) => {
        this.medicalFiles = files;
      },
      error: (error) => {
        console.error('Error loading files:', error);
      }
    });
  }

  onFileUploaded(): void {
    this.loadFiles();
  }

  onFileDeleted(): void {
    this.loadFiles();
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/auth']);
  }
}