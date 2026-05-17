using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTHUVIEN.Models
{
    public class BorrowItemViewModel
    {
        public int TransactionId { get; set; }
        public string UserName { get; set; }
        public string BookTitle { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsReturned { get; set; }
        public bool IsLost { get; set; }
        public string BookId { get; set; }
    }
}