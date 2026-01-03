using BookStoreMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BookStoreMVC.Controllers
{
    public class CartController : Controller
    {
        private readonly IConfiguration _configuration;
        public CartController(IConfiguration configuration) { _configuration = configuration; }

        public IActionResult Index() => View();

        // --- HÀM XỬ LÝ THANH TOÁN & TRỪ KHO ---
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] List<CartItemRequest> cartItems)
        {
            if (cartItems == null || cartItems.Count == 0)
                return Json(new { success = false, message = "Giỏ hàng trống!" });

            string connectionString = _configuration.GetConnectionString("BookStoreDB");

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    foreach (var item in cartItems)
                    {
                        // 1. Kiểm tra xem đủ hàng không (Đã sửa Id -> BookId, Quantity -> Stock)
                        string checkSql = "SELECT Stock FROM Books WHERE BookId = @id";
                        using (var checkCmd = new SqlCommand(checkSql, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@id", item.Id);
                            object result = checkCmd.ExecuteScalar();

                            if (result == null)
                                return Json(new { success = false, message = $"Sách ID {item.Id} không tồn tại trong hệ thống!" });

                            int currentStock = Convert.ToInt32(result);
                            if (currentStock < item.Quantity)
                            {
                                return Json(new { success = false, message = $"Sách ID {item.Id} chỉ còn {currentStock} cuốn trong kho, không đủ bán!" });
                            }
                        }

                        // 2. Nếu đủ thì TRỪ KHO (Đã sửa Quantity -> Stock, Id -> BookId)
                        string updateSql = "UPDATE Books SET Stock = Stock - @qty WHERE BookId = @id";
                        using (var updateCmd = new SqlCommand(updateSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@qty", item.Quantity);
                            updateCmd.Parameters.AddWithValue("@id", item.Id);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }

                // Gợi ý: Bạn có thể viết thêm code lưu vào bảng Orders và OrderDetails tại đây 
                // dựa trên cấu trúc database đã tạo để quản lý đơn hàng.

                return Json(new { success = true, message = "Thanh toán và trừ kho thành công!" });
            }
            catch (Exception ex)
            {
                // Trả về lỗi chi tiết nếu có vấn đề về kết nối hoặc SQL
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }

    // Class nhận dữ liệu từ JSON gửi lên
    public class CartItemRequest
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
    }
}