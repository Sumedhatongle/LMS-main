import { Component, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { FileService } from '../../services/file.service';

@Component({
  selector: 'app-file-upload',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './file-upload.component.html',
  styleUrls: ['./file-upload.component.css']
})
export class FileUploadComponent {
  @Output() fileUploaded = new EventEmitter<void>();

  uploadForm: FormGroup;
  selectedFile: File | null = null;
  loading = false;
  message = '';

  fileTypes = [
    'Lab Report',
    'Prescription',
    'X-Ray',
    'Blood Report',
    'MRI Scan',
    'CT Scan'
  ];

  constructor(
    private fb: FormBuilder,
    private fileService: FileService
  ) {
    this.uploadForm = this.fb.group({
      fileType: ['', [Validators.required]],
      fileName: ['', [Validators.required]]
    });
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      const allowedTypes = ['application/pdf', 'image/jpeg', 'image/png', 'image/jpg'];
      if (allowedTypes.includes(file.type)) {
        this.selectedFile = file;
        this.message = '';
      } else {
        this.message = 'Please select a PDF or image file';
        this.selectedFile = null;
      }
    }
  }

  onSubmit(): void {
    if (this.uploadForm.valid && this.selectedFile) {
      this.loading = true;
      
      const formData = new FormData();
      formData.append('file', this.selectedFile, this.selectedFile.name);
      formData.append('fileType', this.uploadForm.get('fileType')?.value || this.selectedFile.type);
      formData.append('fileName', this.uploadForm.get('fileName')?.value || this.selectedFile.name);

      console.log('Uploading file:', {
        fileName: this.uploadForm.get('fileName')?.value,
        fileType: this.uploadForm.get('fileType')?.value,
        fileSize: this.selectedFile.size
      });

      this.fileService.uploadFile(formData).subscribe({
        next: (response) => {
          console.log('Upload success:', response);
          this.message = 'File uploaded successfully!';
          this.uploadForm.reset();
          this.selectedFile = null;
          this.fileUploaded.emit();
          this.loading = false;
          setTimeout(() => this.message = '', 3000);
        },
        error: (error) => {
          console.error('Upload error details:', {
            status: error.status,
            statusText: error.statusText,
            error: error.error,
            message: error.message,
            url: error.url
          });
          this.message = `Error uploading file: ${error.error?.message || error.statusText || error.message}`;
          this.loading = false;
          setTimeout(() => this.message = '', 5000);
        }
      });
    }
  }
}