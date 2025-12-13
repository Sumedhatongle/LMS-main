import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FileService } from '../../services/file.service';
import { MedicalFile } from '../../models/user.model';

@Component({
  selector: 'app-file-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './file-list.component.html',
  styleUrls: ['./file-list.component.css']
})
export class FileListComponent {
  @Input() files: MedicalFile[] = [];
  @Output() fileDeleted = new EventEmitter<void>();

  showModal = false;
  selectedFile: MedicalFile | null = null;

  constructor(private fileService: FileService) {}

  viewFile(file: MedicalFile): void {
    this.selectedFile = file;
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.selectedFile = null;
  }

  deleteFile(file: MedicalFile): void {
    if (confirm('Are you sure you want to delete this file?')) {
      this.fileService.deleteFile(file.id!).subscribe({
        next: () => {
          this.fileDeleted.emit();
        },
        error: (error) => {
          console.error('Error deleting file:', error);
        }
      });
    }
  }

  getFileUrl(filePath: string): string {
    // If it's already a data URL, return it directly
    if (filePath.startsWith('data:')) {
      return filePath;
    }
    return this.fileService.getFileUrl(filePath);
  }

  isImage(filePath: string): boolean {
    // Check if it's a data URL with image type
    if (filePath.startsWith('data:image/')) {
      return true;
    }
    // Fallback to extension check
    const imageExtensions = ['.jpg', '.jpeg', '.png', '.gif'];
    return imageExtensions.some(ext => filePath.toLowerCase().endsWith(ext));
  }

  isPdf(filePath: string): boolean {
    // Check if it's a data URL with PDF type
    if (filePath.startsWith('data:application/pdf')) {
      return true;
    }
    // Fallback to extension check
    return filePath.toLowerCase().endsWith('.pdf');
  }
}