using System;
using System.Security.Cryptography;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        // string password = args[0]; // 12345Aa@ <--- total 8 char 
        string[] passwords = {
            "Admin@12345",
            "Premium@12345",
            "Regular@12345",
            "Viewer@12345",
            "ToolManager@12345"
        };

        foreach (var pw in passwords)
        {
            string hash = HashPassword(pw);
            Console.Write("Password: ");
            Console.WriteLine(pw);
            Console.Write("SHA256 Hash: ");
            Console.WriteLine(hash);
        }
        // string hash = HashPassword(password);
        // Console.Write("Password: ");
        // Console.WriteLine(password);
        // Console.Write("SHA256 Hash: ");
        // Console.WriteLine(hash);
    }
    
    private static string HashPassword(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
