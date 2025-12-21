using System.Diagnostics;

namespace EFMedicalAPI.Helpers
{
    public static class DebugHelper
    {
        public static void LogFlow(string methodName, string step, object? data = null)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            
            Console.WriteLine($"[{timestamp}] 🔍 {methodName} -> {step}");
            
            if (data != null)
            {
                Console.WriteLine($"[{timestamp}] 📊 Data: {System.Text.Json.JsonSerializer.Serialize(data)}");
            }
            
            Console.WriteLine("".PadRight(50, '-'));
        }
        
        public static void LogError(string methodName, Exception ex)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            Console.WriteLine($"[{timestamp}] ❌ ERROR in {methodName}: {ex.Message}");
        }
    }
}