using System;

namespace BookStoreMVC.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string FullName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal FinalTotal { get; set; }
        public string Status { get; set; }
    }
}