namespace BookStoreMVC.Models
{
    public class User
    {
        public int UserId { get; set; } // Phải có dòng này để hết lỗi CS0117
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
    }
}