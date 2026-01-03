using System.Collections.Generic;

namespace BookStoreMVC.Models
{
    public class AdminDashboardVM
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public List<User> Users { get; set; } = new List<User>();
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Coupon> Coupons { get; set; } = new List<Coupon>();
        public List<InventoryImportVM> Imports { get; set; } = new List<InventoryImportVM>();
    }

    public class InventoryImportVM
    {
        public int ImportId { get; set; }
        public string BookTitle { get; set; }
        public int Quantity { get; set; }
        public decimal ImportPrice { get; set; }
        public System.DateTime ImportDate { get; set; }
    }
}