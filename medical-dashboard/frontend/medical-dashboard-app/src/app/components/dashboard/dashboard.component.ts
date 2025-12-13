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
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      if (!user) {
        this.router.navigate(['/auth']);
      }
    });

    this.loadFiles();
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