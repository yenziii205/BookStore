using System;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;

namespace BookStoreMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<string> _passwordHasher = new PasswordHasher<string>();

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            username = (username ?? string.Empty).Trim();
            password = password ?? string.Empty;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Tài kho?n ho?c m?t kh?u không ?úng!";
                return View();
            }

            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? string.Empty;
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                // Try match by Username OR Email
                const string query = "SELECT Username, Email, Password, Role, FullName FROM Users WHERE Username = @u OR Email = @u";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);

                using var reader = cmd.ExecuteReader(CommandBehavior.SingleRow);
                if (!reader.Read())
                {
                    ViewBag.Error = "Tài kho?n ho?c m?t kh?u không ?úng!";
                    return View();
                }

                var storedUsername = reader["Username"]?.ToString();
                var storedEmail = reader["Email"]?.ToString();
                var storedPassword = reader["Password"]?.ToString() ?? string.Empty;
                var role = reader["Role"]?.ToString() ?? "User";
                var fullName = reader["FullName"]?.ToString() ?? storedUsername ?? storedEmail ?? username;

                // 1) If stored password appears to be a hashed value, verify with PasswordHasher
                bool verified = false;
                try
                {
                    var result = _passwordHasher.VerifyHashedPassword(null, storedPassword, password);
                    verified = result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded;
                }
                catch
                {
                    // storedPassword not a hash or verification failed; fall back to plaintext compare below
                }

                // 2) Fallback plaintext compare (if registration saved plaintext)
                if (!verified && string.Equals(storedPassword, password))
                {
                    verified = true;
                }

                if (!verified)
                {
                    ViewBag.Error = "Tài kho?n ho?c m?t kh?u không ?úng!";
                    return View();
                }

                // Set session and redirect
                HttpContext.Session.SetString("Username", storedUsername ?? storedEmail ?? username);
                HttpContext.Session.SetString("Role", role);
                HttpContext.Session.SetString("FullName", fullName);

                if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Temporary helpful error - in production log and show friendly message
                ViewBag.Error = "L?i khi ??ng nh?p. Vui lòng th? l?i.";
                // Optionally: ViewBag.Debug = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public IActionResult DemoLogin()
        {
            HttpContext.Session.SetString("Username", "sano_demo");
            HttpContext.Session.SetString("Role", "User");
            HttpContext.Session.SetString("FullName", "Khách hàng demo Sano");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}