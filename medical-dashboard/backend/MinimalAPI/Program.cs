using MySql.Data.MySqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 50 * 1024 * 1024; // 50MB
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

string connectionString = "Server=localhost;Database=MedicalDashboard;Uid=root;Pwd=sumedha;";

app.UseCors("AllowAll");

app.MapGet("/api/auth", () => new { message = "Auth API is working" });

app.MapPost("/api/auth/signup", (object request) => 
{
    try
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        
        var cmd = new MySqlCommand("INSERT INTO Users (FullName, Email, Gender, PhoneNumber, PasswordHash) VALUES ('Test User', 'test@test.com', 'Male', '1234567890', 'hashed')", connection);
        cmd.ExecuteNonQuery();
        
        return new { message = "User created successfully", user = new { id = 1, fullName = "Test User", email = "test@test.com" } };
    }
    catch (Exception ex)
    {
        return new { message = "Database error: " + ex.Message };
    }
});

app.MapPost("/api/auth/login", (object request) => 
{
    return new { message = "Login successful", user = new { id = 1, fullName = "Test User", email = "test@test.com" } };
});

app.MapGet("/api/files", () => 
{
    try
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        
        var cmd = new MySqlCommand("SELECT * FROM MedicalFiles", connection);
        var reader = cmd.ExecuteReader();
        
        var files = new List<object>();
        while (reader.Read())
        {
            files.Add(new { 
                id = reader.GetInt32("Id"),
                fileName = reader.GetString("FileName"),
                fileType = reader.GetString("FileType"),
                filePath = reader.GetString("FilePath"),
                uploadDate = reader.GetDateTime("UploadDate")
            });
        }
        
        return files.ToArray();
    }
    catch
    {
        return new object[] { };
    }
});

app.MapPost("/api/files/upload", (IFormFile file, string fileType, string fileName) => 
{
    try
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        
        var cmd = new MySqlCommand("INSERT INTO MedicalFiles (FileName, FileType, FilePath, UserId) VALUES (@name, @type, @path, 1)", connection);
        cmd.Parameters.AddWithValue("@name", fileName);
        cmd.Parameters.AddWithValue("@type", fileType);
        cmd.Parameters.AddWithValue("@path", file.FileName);
        
        cmd.ExecuteNonQuery();
        
        return new { message = "File uploaded successfully", file = new { id = 1, fileName, fileType, filePath = file.FileName, uploadDate = DateTime.Now } };
    }
    catch (Exception ex)
    {
        return new { message = "Database error: " + ex.Message };
    }
});

app.MapGet("/api/auth/profile", () => 
{
    try
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        
        var cmd = new MySqlCommand("SELECT * FROM Users LIMIT 1", connection);
        var reader = cmd.ExecuteReader();
        
        if (reader.Read())
        {
            return new { 
                message = "Profile data", 
                user = new { 
                    id = reader.GetInt32("Id"),
                    fullName = reader.GetString("FullName"),
                    email = reader.GetString("Email"),
                    gender = reader.GetString("Gender"),
                    phoneNumber = reader.GetString("PhoneNumber")
                }
            };
        }
        
        return new { message = "No user found" };
    }
    catch (Exception ex)
    {
        return new { message = "Database error: " + ex.Message };
    }
});

app.MapPut("/api/auth/profile", (object request) => 
{
    try
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        
        var cmd = new MySqlCommand("UPDATE Users SET FullName='Updated User', Email='updated@test.com' WHERE Id=1", connection);
        cmd.ExecuteNonQuery();
        
        return new { message = "Profile updated successfully", user = new { id = 1, fullName = "Updated User", email = "updated@test.com" } };
    }
    catch (Exception ex)
    {
        return new { message = "Database error: " + ex.Message };
    }
});

app.Run("http://localhost:5002");