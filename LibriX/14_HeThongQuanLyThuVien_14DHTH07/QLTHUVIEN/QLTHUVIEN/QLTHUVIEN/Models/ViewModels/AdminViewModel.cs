using System;
using System.Collections.Generic;
using QLTHUVIEN.Models;

namespace QLTHUVIEN.Models.ViewModels
{
    public class AdminViewModel
    {
        public int TotalBorrows { get; set; }
        public int TotalBooksSold { get; set; }
        public decimal TotalSalesRevenue { get; set; }
        public int TotalUsers { get; set; }

        public List<Books> Books { get; set; }
        public List<Users> Users { get; set; }
        public List<Transactions> Transactions { get; set; }
        public List<Announcements> Announcements { get; set; }
        public List<DigitalResources> DigitalResources { get; set; }
        public List<Documents> Documents { get; set; }

        public List<DashboardChartData> BorrowByCategory { get; set; }
        public List<DashboardChartData> SalesByDate { get; set; }

        public List<BorrowItemViewModel> ActiveBorrows { get; set; }

        // ĐỔI TÊN Ở ĐÂY
        public List<DashboardOrderViewModel> BuyOrders { get; set; }
    }

    public class DashboardChartData { public string Name { get; set; } public int Value { get; set; } public decimal DecimalValue { get; set; } }

    public class BorrowItemViewModel { public int TransactionId { get; set; } public string UserName { get; set; } public string BookTitle { get; set; } public string BookId { get; set; } public DateTime? BorrowDate { get; set; } public DateTime? DueDate { get; set; } public bool IsReturned { get; set; } public bool IsLost { get; set; } public string Status { get; set; } }

    // ĐỔI TÊN CLASS NÀY THÀNH DashboardOrderViewModel ĐỂ KHÔNG TRÙNG
    public class DashboardOrderViewModel
    {
        public int TransactionId { get; set; }
        public string UserName { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public List<TransactionItems> Items { get; set; }
    }
}