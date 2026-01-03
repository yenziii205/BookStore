using BookStoreMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity; // Bắt buộc có dòng này để dùng PasswordHasher

namespace BookStoreMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;
        // Công cụ mã hóa mật khẩu
        private readonly PasswordHasher<string> _passwordHasher = new PasswordHasher<string>();

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // --- 1. ĐĂNG NHẬP (Đã sửa lỗi Base-64) ---
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Kiểm tra dữ liệu nhập vào
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập tài khoản và mật khẩu!";
                return View();
            }

            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Tìm user theo Username hoặc Email
                    string query = "SELECT * FROM Users WHERE Username = @u OR Email = @u";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Lấy thông tin từ Database
                                var dbPass = reader["Password"]?.ToString() ?? "";
                                var dbRole = reader["Role"]?.ToString() ?? "Customer";
                                var dbName = reader["FullName"]?.ToString() ?? username;
                                var dbEmail = reader["Email"]?.ToString() ?? "";

                                // --- LOGIC QUAN TRỌNG: KIỂM TRA MẬT KHẨU KÉP ---
                                bool isCorrect = false;

                                try
                                {
                                    // CÁCH 1: Thử giải mã (Dành cho tài khoản MỚI đăng ký)
                                    var result = _passwordHasher.VerifyHashedPassword(null, dbPass, password);
                                    if (result == PasswordVerificationResult.Success)
                                    {
                                        isCorrect = true;
                                    }
                                }
                                catch
                                {
                                    // CÁCH 2: Nếu lỗi Base-64 -> Thử so sánh thường (Dành cho tài khoản CŨ hoặc Admin tạo tay)
                                    // (Bỏ qua lỗi và chạy xuống dòng dưới)
                                }

                                // Nếu Cách 1 lỗi, kiểm tra tiếp Cách 2
                                if (!isCorrect && dbPass == password)
                                {
                                    isCorrect = true;
                                }

                                // --- KẾT QUẢ ---
                                if (isCorrect)
                                {
                                    // Lưu Session
                                    HttpContext.Session.SetString("Username", reader["Username"].ToString());
                                    HttpContext.Session.SetString("Role", dbRole);
                                    HttpContext.Session.SetString("FullName", dbName);
                                    HttpContext.Session.SetString("Email", dbEmail);

                                    // Phân quyền chuyển trang
                                    if (dbRole == "Admin")
                                    {
                                        return RedirectToAction("Index", "Admin");
                                    }
                                    else
                                    {
                                        return RedirectToAction("Index", "Home");
                                    }
                                }
                            }
                        }
                    }
                }

                // Nếu chạy hết code mà không return -> Sai mật khẩu
                ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi hệ thống: " + ex.Message;
                return View();
            }
        }

        // --- 2. ĐĂNG KÝ (Lưu mật khẩu có Mã hóa) ---
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string password, string fullname, string email)
        {
            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Kiểm tra trùng tên đăng nhập
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @u";
                    using (var cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                            return View();
                        }
                    }

                    // 2. Mã hóa mật khẩu trước khi lưu (Bảo mật)
                    string hashedPassword = _passwordHasher.HashPassword(null, password);

                    // 3. Thêm vào Database (Mặc định Role là 'Customer')
                    string insertQuery = @"INSERT INTO Users (Username, Password, FullName, Email, Role) 
                                           VALUES (@u, @p, @fn, @e, 'Customer')";

                    using (var cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", hashedPassword); // Lưu mật khẩu ĐÃ MÃ HÓA
                        cmd.Parameters.AddWithValue("@fn", fullname ?? username);
                        cmd.Parameters.AddWithValue("@e", email ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi đăng ký: " + ex.Message;
                return View();
            }
        }

        // --- 3. ĐĂNG XUẤT ---
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ... (Các code khác giữ nguyên)

        // --- 4. HỒ SƠ CÁ NHÂN ---
        [HttpGet]
        public IActionResult Profile()
        {
            // 1. Kiểm tra xem đã đăng nhập chưa
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login");
            }

            // 2. Lấy thông tin từ Session đưa vào Model
            var user = new User
            {
                Username = HttpContext.Session.GetString("Username"),
                FullName = HttpContext.Session.GetString("FullName"),
                Email = HttpContext.Session.GetString("Email"),
                Role = HttpContext.Session.GetString("Role")
            };

            return View(user); // Gửi biến 'user' sang View
        }
    }
}