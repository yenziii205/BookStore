using BookStoreMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient; // Dùng thư viện mới nhất

namespace BookStoreMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _configuration;

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            var model = new AdminDashboardVM();
            string connStr = _configuration.GetConnectionString("BookStoreDB");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1. Lấy danh sách Sách
                var cmd1 = new SqlCommand("SELECT * FROM Books", conn);
                using (var r = cmd1.ExecuteReader())
                {
                    while (r.Read()) model.Books.Add(new Book
                    {
                        Id = (int)r["BookId"],
                        Title = r["Title"].ToString(),
                        Stock = (int)r["Stock"],
                        Price = (decimal)r["Price"],
                        Category = r["Category"].ToString(),
                        Image = r["Image"].ToString()
                    });
                }

                // 2. Lấy danh sách Người dùng
                var cmd2 = new SqlCommand("SELECT UserId, Username, Email, Role FROM Users", conn);
                using (var r = cmd2.ExecuteReader())
                {
                    while (r.Read()) model.Users.Add(new User
                    {
                        UserId = (int)r["UserId"],
                        Username = r["Username"].ToString(),
                        Email = r["Email"].ToString(),
                        Role = r["Role"].ToString()
                    });
                }

                // 3. Lấy danh sách Đơn hàng
                var cmd3 = new SqlCommand("SELECT OrderId, FullName, OrderDate, FinalTotal, Status FROM Orders ORDER BY OrderDate DESC", conn);
                using (var r = cmd3.ExecuteReader())
                {
                    while (r.Read()) model.Orders.Add(new Order
                    {
                        OrderId = (int)r["OrderId"],
                        FullName = r["FullName"].ToString(),
                        OrderDate = (DateTime)r["OrderDate"],
                        FinalTotal = (decimal)r["FinalTotal"],
                        Status = r["Status"].ToString()
                    });
                }

                // 4. Lấy danh sách Mã giảm giá
                var cmd4 = new SqlCommand("SELECT * FROM Coupons", conn);
                using (var r = cmd4.ExecuteReader())
                {
                    while (r.Read()) model.Coupons.Add(new Coupon
                    {
                        CouponCode = r["CouponCode"].ToString(),
                        Description = r["Description"].ToString(),
                        DiscountValue = (decimal)r["DiscountValue"]
                    });
                }

                // 5. Lấy Lịch sử nhập kho
                var cmd5 = new SqlCommand("SELECT i.*, b.Title FROM InventoryImports i JOIN Books b ON i.BookId = b.BookId", conn);
                using (var r = cmd5.ExecuteReader())
                {
                    while (r.Read()) model.Imports.Add(new InventoryImportVM
                    {
                        ImportId = (int)r["ImportId"],
                        BookTitle = r["Title"].ToString(),
                        Quantity = (int)r["Quantity"],
                        ImportPrice = (decimal)r["ImportPrice"],
                        ImportDate = (DateTime)r["ImportDate"]
                    });
                }
            }
            return View(model);
        }
        // 2. XÓA SÁCH
        public IActionResult Delete(int id)
        {
            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Books WHERE BookId = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }

        // 3. THÊM SÁCH (Xử lý từ Modal)
        [HttpPost]
        public IActionResult Create(Book book)
        {
            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Books (Title, Author, Price, Image, Category, Description) 
                                 VALUES (@Title, @Author, @Price, @Image, @Category, @Description)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", book.Title ?? "");
                    cmd.Parameters.AddWithValue("@Author", book.Author ?? "");
                    cmd.Parameters.AddWithValue("@Price", book.Price);
                    cmd.Parameters.AddWithValue("@Image", string.IsNullOrEmpty(book.Image) ? "https://via.placeholder.com/300" : book.Image);
                    cmd.Parameters.AddWithValue("@Category", book.Category ?? "Khác");
                    cmd.Parameters.AddWithValue("@Description", book.Description ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }

        // 4. SỬA SÁCH (Chuyển sang trang riêng)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Book book = new Book();
            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Books WHERE BookId = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            book.Id = (int)reader["BookId"];
                            book.Title = reader["Title"].ToString();
                            book.Author = reader["Author"].ToString();
                            book.Price = Convert.ToDecimal(reader["Price"]);
                            book.Image = reader["Image"].ToString();
                            book.Category = reader["Category"].ToString();
                            book.Description = reader["Description"].ToString();
                        }
                        else return NotFound();
                    }
                }
            }
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book book)
        {
            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Books SET Title=@Title, Author=@Author, Price=@Price, Image=@Image, Category=@Category, Description=@Description WHERE BookId=@Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", book.Id);
                    cmd.Parameters.AddWithValue("@Title", book.Title ?? "");
                    cmd.Parameters.AddWithValue("@Author", book.Author ?? "");
                    cmd.Parameters.AddWithValue("@Price", book.Price);
                    cmd.Parameters.AddWithValue("@Image", book.Image ?? "");
                    cmd.Parameters.AddWithValue("@Category", book.Category ?? "");
                    cmd.Parameters.AddWithValue("@Description", book.Description ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }

        // --- XÓA SÁCH ---
        [HttpPost]
        public IActionResult DeleteBook(int id)
        {
            string connStr = _configuration.GetConnectionString("BookStoreDB");
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "DELETE FROM Books WHERE BookId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Json(new { success = true, message = "Đã xóa thành công!" });
        }

        // --- CẬP NHẬT MÃ GIẢM GIÁ (Ví dụ cho image_5a7fce.png) ---
        [HttpPost]
        public IActionResult UpdateCoupon(Coupon model)
        {
            string connStr = _configuration.GetConnectionString("BookStoreDB");
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "UPDATE Coupons SET DiscountValue = @val, Description = @desc WHERE CouponCode = @code";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@val", model.DiscountValue);
                cmd.Parameters.AddWithValue("@desc", model.Description);
                cmd.Parameters.AddWithValue("@code", model.CouponCode);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}