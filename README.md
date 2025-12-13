# Medical Dashboard System

A comprehensive medical dashboard application built with Angular frontend and .NET Core backend.

## Project Structure

```
medical-dashboard/
├── frontend/
│   └── medical-dashboard-app/    # Angular application
├── backend/
│   ├── EFMedicalAPI/            # Entity Framework API (Port 5219)
│   ├── MedicalDashboard.API/    # Main API
│   ├── MinimalAPI/              # Minimal API
│   └── SimpleAPI/               # Simple API
```

## Features

- User authentication and registration
- File upload and management
- Medical file viewing (images, PDFs)
- Responsive dashboard interface

## Technology Stack

### Frontend
- Angular 17+
- TypeScript
- Tailwind CSS
- Standalone components

### Backend
- .NET 9.0
- Entity Framework Core
- MySQL Database
- RESTful APIs

## Setup Instructions

### Prerequisites
- Node.js (v18+)
- .NET 9.0 SDK
- MySQL Server

### Frontend Setup
```bash
cd medical-dashboard/frontend/medical-dashboard-app
npm install
ng serve
```

### Backend Setup
```bash
cd medical-dashboard/backend/EFMedicalAPI
dotnet restore
dotnet run
```

## Database Configuration

Update connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MedicalDashboard;Uid=root;Pwd=your_password;"
  }
}
```

## API Endpoints

- **EFMedicalAPI**: `http://localhost:5219/api`
- **Test Endpoint**: `GET /api/test`
- **Auth**: `POST /api/auth/register`, `POST /api/auth/login`
- **Files**: `GET /api/files`, `POST /api/files/upload`

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request