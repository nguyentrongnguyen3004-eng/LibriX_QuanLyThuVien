using System.Collections.Generic;
using QLTHUVIEN.Models;

namespace QLTHUVIEN.Models
{
    public class StoreViewModel
    {
        public string ActiveTab { get; set; }
        public string SearchTerm { get; set; }
        public string CategoryFilter { get; set; }
        public List<string> Categories { get; set; }

        // Dùng ViewModel riêng cho từng cuốn sách để hiển thị Sao và Tim
        public List<BookStoreItem> Books { get; set; }
    }

    public class BookStoreItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string CoverUrl { get; set; }
        public decimal? Price { get; set; }
        public int? BorrowStock { get; set; }
        public int? SaleStock { get; set; }
        public string Category { get; set; }

        // --- CÁC TRƯỜNG QUAN TRỌNG ĐỂ HIỆN SAO & TIM ---
        public double AverageRating { get; set; } // Điểm sao trung bình (Ví dụ: 4.5)
        public bool IsLiked { get; set; }         // Đã thả tim chưa?
    }
}