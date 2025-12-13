# Medical Record Dashboard

A comprehensive medical record management system built with Angular frontend and .NET backend.

## Features

- **User Authentication**: Session-based authentication with sign-up and login
- **Profile Management**: Edit personal details including name, email, gender, and phone number
- **File Upload**: Upload medical files (Lab Reports, Prescriptions, X-Rays, Blood Reports, MRI Scans, CT Scans)
- **File Management**: View, preview, and delete uploaded files
- **Responsive Design**: Built with Tailwind CSS for mobile-friendly interface

## Tech Stack

### Frontend
- Angular 18+ with standalone components
- Tailwind CSS for styling
- TypeScript
- Reactive Forms
- HTTP Client for API communication

### Backend
- .NET 9 Web API
- Entity Framework Core
- MySQL Database
- Session-based authentication
- File upload and management

## Project Structure

```
medical-dashboard/
├── frontend/
│   └── medical-dashboard-app/
│       ├── src/
│       │   ├── app/
│       │   │   ├── components/
│       │   │   │   ├── auth/
│       │   │   │   ├── dashboard/
│       │   │   │   ├── profile/
│       │   │   │   ├── file-upload/
│       │   │   │   └── file-list/
│       │   │   ├── services/
│       │   │   └── models/
│       │   └── styles.css
│       └── package.json
└── backend/
    └── MedicalDashboard.API/
        ├── Controllers/
        ├── Services/
        ├── Models/
        ├── DTOs/
        ├── Data/
        └── Program.cs
```

## Setup Instructions

### Prerequisites
- Node.js (v18 or higher)
- Angular CLI (`npm install -g @angular/cli`)
- .NET 9 SDK
- MySQL Server

### Database Setup
1. Install MySQL Server
2. Create a database named `MedicalDashboard`
3. Update the connection string in `backend/MedicalDashboard.API/appsettings.json` if needed

### Backend Setup
1. Navigate to the backend directory:
   ```bash
   cd backend/MedicalDashboard.API
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:7001`

### Frontend Setup
1. Navigate to the frontend directory:
   ```bash
   cd frontend/medical-dashboard-app
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   ng serve
   ```

The application will be available at `http://localhost:4200`

## API Endpoints

### Authentication
- `POST /api/auth/signup` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/logout` - User logout
- `PUT /api/auth/profile` - Update user profile
- `GET /api/auth/me` - Get current user

### Files
- `POST /api/files/upload` - Upload medical file
- `GET /api/files` - Get user's files
- `DELETE /api/files/{id}` - Delete file
- `GET /api/files/download/{fileName}` - Download file

## Usage

1. **Sign Up**: Create a new account with full name, email, gender, phone number, and password
2. **Login**: Sign in with email and password
3. **Profile Management**: Update personal information on the left side of the dashboard
4. **File Upload**: Use the right side form to upload medical files with type and description
5. **File Management**: View all uploaded files in the bottom section with preview and delete options

## File Types Supported
- Lab Report
- Prescription
- X-Ray
- Blood Report
- MRI Scan
- CT Scan

## File Formats Supported
- PDF files
- Image files (JPG, JPEG, PNG)

## Security Features
- Password hashing using SHA256
- Session-based authentication
- File type validation
- CORS configuration for secure API access

## Development Notes
- The application uses session-based authentication instead of JWT for simplicity
- Files are stored on the server filesystem with unique names
- Database is automatically created on first run
- CORS is configured to allow requests from the Angular development server

## Future Enhancements
- JWT authentication
- Profile image upload
- File encryption
- Advanced file search and filtering
- Email notifications
- Audit logging