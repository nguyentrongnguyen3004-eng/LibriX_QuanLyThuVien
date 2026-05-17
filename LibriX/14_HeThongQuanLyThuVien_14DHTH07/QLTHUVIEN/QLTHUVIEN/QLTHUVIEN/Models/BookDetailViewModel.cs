using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTHUVIEN.Models
{
    public class BookDetailViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string CoverUrl { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int BorrowStock { get; set; }
        public int SaleStock { get; set; }
        public decimal Price { get; set; }
        public bool IsAdmin { get; set; }

        public bool IsLiked { get; set; }
        public bool IsReserved { get; set; }

        public List<ReviewViewModel> Reviews { get; set; } = new List<ReviewViewModel>();
        public string AiAnalysis { get; set; }
    }
}