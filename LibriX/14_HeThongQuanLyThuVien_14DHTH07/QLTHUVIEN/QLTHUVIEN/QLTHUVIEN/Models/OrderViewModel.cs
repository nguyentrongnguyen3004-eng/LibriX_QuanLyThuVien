using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTHUVIEN.Models
{
    public class OrderViewModel
    {
        public int TransactionId { get; set; }
        public string UserName { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } // Processing, Ready, Received, Cancelled
        public List<TransactionItems> Items { get; set; }
    }
}