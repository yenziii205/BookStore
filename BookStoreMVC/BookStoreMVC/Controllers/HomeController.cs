using BookStoreMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient; // ĐÃ ĐỔI SANG THƯ VIỆN CHUẨN MỚI

namespace BookStoreMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            List<Book> books = new List<Book>();

            // Dùng dấu ?? "" để đảm bảo không bao giờ bị null
            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Books";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                books.Add(new Book
                                {
                                    // Ép kiểu an toàn (int) và ToString() để tránh lỗi Null
                                    Id = (int)reader["BookId"],
                                    Title = reader["Title"]?.ToString() ?? "Không tên",
                                    Author = reader["Author"]?.ToString() ?? "Ẩn danh",
                                    Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                                    Image = reader["Image"]?.ToString() ?? "",
                                    Category = reader["Category"]?.ToString() ?? "Khác",
                                    Description = reader["Description"]?.ToString() ?? ""
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Nếu lỗi kết nối, in ra Console để debug (Web sẽ không sập)
                Console.WriteLine("Lỗi SQL: " + ex.Message);
            }

            return View(books);
        }

        public IActionResult Details(int id)
        {
            Book mainBook = new Book();
            List<Book> relatedBooks = new List<Book>();
            string connectionString = _configuration.GetConnectionString("BookStoreDB") ?? "";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Lấy thông tin cuốn sách chính
                    string queryMain = "SELECT * FROM Books WHERE BookId = @id";
                    using (SqlCommand cmd = new SqlCommand(queryMain, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                mainBook = new Book
                                {
                                    Id = (int)reader["BookId"],
                                    Title = reader["Title"]?.ToString() ?? "",
                                    Author = reader["Author"]?.ToString() ?? "",
                                    Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                                    Image = reader["Image"]?.ToString() ?? "",
                                    Category = reader["Category"]?.ToString() ?? "",
                                    Description = reader["Description"]?.ToString() ?? ""
                                };
                            }
                            else return NotFound();
                        }
                    }

                    // 2. Lấy 4 cuốn sách liên quan (Cùng Category, khác ID)
                    // Chỉ chạy khi đã tìm thấy sách chính
                    if (mainBook.Id != 0)
                    {
                        string queryRelated = "SELECT TOP 4 * FROM Books WHERE Category = @cat AND BookId != @id";
                        using (SqlCommand cmd = new SqlCommand(queryRelated, conn))
                        {
                            cmd.Parameters.AddWithValue("@cat", mainBook.Category);
                            cmd.Parameters.AddWithValue("@id", id);
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    relatedBooks.Add(new Book
                                    {
                                        Id = (int)reader["BookId"],
                                        Title = reader["Title"]?.ToString() ?? "",
                                        Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                                        Image = reader["Image"]?.ToString() ?? ""
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi chi tiết: " + ex.Message);
            }

            // Truyền sách liên quan qua ViewBag
            ViewBag.RelatedBooks = relatedBooks;

            return View(mainBook);
        }
    }
}