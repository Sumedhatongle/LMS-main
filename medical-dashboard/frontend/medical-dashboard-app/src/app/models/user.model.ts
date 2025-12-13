export interface User {
  id?: number;
  fullName: string;
  email: string;
  gender: 'Male' | 'Female';
  phoneNumber: string;
  profileImage?: string;
}

export interface SignUpRequest {
  fullName: string;
  email: string;
  gender: 'Male' | 'Female';
  phoneNumber: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface MedicalFile {
  id?: number;
  fileName: string;
  fileType: string;
  filePath: string;
  uploadDate?: Date;
  userId?: number;
}