# Medical Dashboard - Data Flow Interview Guide

## 🎯 **Project Overview for Interview**

**Project**: Medical Dashboard System  
**Tech Stack**: Angular 17 + .NET 9.0 + MySQL + Entity Framework  
**Purpose**: Secure medical file management with user authentication

---

## 📊 **Complete Data Flow Architecture**

```
┌─────────────────┐    HTTP/HTTPS     ┌─────────────────┐    EF Core    ┌─────────────────┐
│   Angular App   │ ◄──────────────► │   .NET API      │ ◄──────────► │   MySQL DB      │
│  (Port 4200)    │                  │  (Port 5219)    │              │  (Port 3306)    │
└─────────────────┘                  `└─────────────────┘              └─────────────────┘
```

---

## 🔄 **1. User Registration Flow**

### **Frontend (Angular)**
```typescript
// auth.component.ts
onSubmit() {
  const userData = {
    fullName: "John Doe",
    email: "john@example.com", 
    gender: "Male",
    phoneNumber: "1234567890",
    password: "password123"
  };
  
  this.authService.signUp(userData).subscribe({
    next: (response) => {
      // Store user data and redirect
      this.authService.setCurrentUser(response.user);
      this.router.navigate(['/dashboard']);
    }
  });
}
```

### **Service Layer**
```typescript
// auth.service.ts
signUp(signUpData: SignUpRequest): Observable<any> {
  return this.http.post(`${this.apiUrl}/auth/signup`, signUpData);
}
```

### **Backend (.NET API)**
```csharp
// AuthController.cs
[HttpPost("signup")]
public async Task<IActionResult> SignUp([FromBody] SignUpRequest request)
{
    // Hash password
    var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
    
    // Create user entity
    var user = new User
    {
        FullName = request.FullName,
        Email = request.Email,
        Gender = request.Gender,
        PhoneNumber = request.PhoneNumber,
        PasswordHash = passwordHash
    };
    
    // Save to database
    _context.Users.Add(user);
    await _context.SaveChangesAsync();
    
    return Ok(new { user = user, message = "User created successfully" });
}
```

### **Database**
```sql
-- Users table gets new record
INSERT INTO Users (FullName, Email, Gender, PhoneNumber, PasswordHash, CreatedAt)
VALUES ('John Doe', 'john@example.com', 'Male', '1234567890', '$2a$11$...', NOW());
```

---

## 📁 **2. File Upload Flow**

### **Frontend (Angular)**
```typescript
// file-upload.component.ts
onSubmit() {
  const formData = new FormData();
  formData.append('file', this.selectedFile);
  formData.append('fileType', 'Lab Report');
  formData.append('fileName', 'Blood Test Results');
  
  this.fileService.uploadFile(formData).subscribe({
    next: (response) => {
      this.message = 'File uploaded successfully!';
      this.fileUploaded.emit(); // Refresh file list
    }
  });
}
```

### **Service Layer**
```typescript
// file.service.ts
uploadFile(formData: FormData): Observable<any> {
  return this.http.post(`${this.apiUrl}/files/upload`, formData);
}
```

### **Backend (.NET API)**
```csharp
// FilesController.cs
[HttpPost("upload")]
public async Task<IActionResult> UploadFile([FromForm] IFormFile file, 
                                          [FromForm] string fileType, 
                                          [FromForm] string fileName)
{
    // Convert file to base64 (for demo - in production use file storage)
    using var memoryStream = new MemoryStream();
    await file.CopyToAsync(memoryStream);
    var fileBytes = memoryStream.ToArray();
    var base64String = Convert.ToBase64String(fileBytes);
    var dataUrl = $"data:{file.ContentType};base64,{base64String}";
    
    // Create medical file entity
    var medicalFile = new MedicalFile
    {
        FileName = fileName,
        FileType = fileType,
        FilePath = dataUrl, // Store as base64 data URL
        UserId = GetCurrentUserId(),
        UploadDate = DateTime.UtcNow
    };
    
    // Save to database
    _context.MedicalFiles.Add(medicalFile);
    await _context.SaveChangesAsync();
    
    return Ok(new { message = "File uploaded successfully", file = medicalFile });
}
```

### **Database**
```sql
-- MedicalFiles table gets new record
INSERT INTO MedicalFiles (FileName, FileType, FilePath, UserId, UploadDate)
VALUES ('Blood Test Results', 'Lab Report', 'data:application/pdf;base64,JVBERi0xLjQ...', 1, NOW());
```

---

## 📋 **3. File Retrieval Flow**

### **Frontend (Angular)**
```typescript
// dashboard.component.ts
ngOnInit() {
  this.loadFiles();
}

loadFiles() {
  this.fileService.getFiles().subscribe({
    next: (files) => {
      this.files = files;
    }
  });
}
```

### **Service Layer**
```typescript
// file.service.ts
getFiles(): Observable<MedicalFile[]> {
  return this.http.get<MedicalFile[]>(`${this.apiUrl}/files`);
}
```

### **Backend (.NET API)**
```csharp
// FilesController.cs
[HttpGet]
public async Task<IActionResult> GetFiles()
{
    var userId = GetCurrentUserId();
    var files = await _context.MedicalFiles
        .Where(f => f.UserId == userId)
        .OrderByDescending(f => f.UploadDate)
        .ToListAsync();
    
    return Ok(files);
}
```

### **Database Query**
```sql
-- Retrieve user's files
SELECT Id, FileName, FileType, FilePath, UploadDate 
FROM MedicalFiles 
WHERE UserId = 1 
ORDER BY UploadDate DESC;
```

---

## 🔐 **4. Authentication Flow**

### **Login Process**
```typescript
// Frontend
login(credentials) {
  return this.http.post('/api/auth/login', credentials)
    .pipe(
      tap(response => {
        localStorage.setItem('currentUser', JSON.stringify(response.user));
        this.currentUserSubject.next(response.user);
      })
    );
}
```

### **Auth Guard Protection**
```typescript
// auth.guard.ts
canActivate(): boolean {
  if (this.authService.isAuthenticated()) {
    return true;
  }
  this.router.navigate(['/auth']);
  return false;
}
```

---

## 🎤 **Interview Questions & Answers**

### **Q1: How does data flow from Angular to .NET API?**
**Answer**: 
1. Angular component captures user input
2. Service layer makes HTTP calls using HttpClient
3. Data is sent as JSON/FormData to .NET API endpoints
4. API controllers process requests and interact with database via Entity Framework
5. Response is sent back to Angular and displayed in components

### **Q2: How do you handle file uploads?**
**Answer**:
1. Frontend uses FormData to send multipart/form-data
2. Backend receives IFormFile parameter
3. File is converted to base64 for storage (or saved to file system)
4. File metadata stored in database with reference to actual file

### **Q3: How is security implemented?**
**Answer**:
1. Password hashing using BCrypt
2. JWT tokens for authentication (can be added)
3. CORS configuration for cross-origin requests
4. Auth guards protecting routes
5. User-specific data filtering in API

### **Q4: How do you manage state in Angular?**
**Answer**:
1. Services with BehaviorSubject for reactive state management
2. localStorage for persistence
3. Component communication via @Input/@Output
4. Observable patterns for async data handling

### **Q5: Database design explanation?**
**Answer**:
- **Users table**: Stores user authentication and profile data
- **MedicalFiles table**: Stores file metadata with foreign key to Users
- **One-to-Many relationship**: One user can have multiple medical files
- **Entity Framework handles ORM mapping and relationships**

---

## 🚀 **Demo Script for Interview**

### **Step 1: Show Architecture**
"This is a full-stack medical dashboard with Angular frontend, .NET API backend, and MySQL database."

### **Step 2: Demonstrate Registration**
"When a user registers, the Angular form captures data, sends it to the .NET API, which hashes the password and stores it in MySQL."

### **Step 3: Show File Upload**
"File upload uses FormData from Angular, processed by .NET API, converted to base64, and stored in database with metadata."

### **Step 4: Explain Security**
"We implement password hashing, CORS configuration, and route guards for security."

### **Step 5: Database Integration**
"Entity Framework provides ORM capabilities, handling database operations with strongly-typed models."

---

## 💡 **Key Technical Points to Mention**

1. **Separation of Concerns**: Frontend handles UI, backend handles business logic
2. **RESTful API Design**: Standard HTTP methods and status codes
3. **Entity Framework**: Code-first approach with migrations
4. **Reactive Programming**: Observables for async operations
5. **Component Architecture**: Modular, reusable Angular components
6. **Error Handling**: Try-catch blocks and HTTP error interceptors
7. **Data Validation**: Both client-side and server-side validation

This comprehensive guide covers all aspects of the data flow and will help you confidently explain your medical dashboard project in interviews!