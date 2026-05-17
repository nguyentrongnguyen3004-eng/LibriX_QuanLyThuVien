using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTHUVIEN.Models
{
    public class CartItemViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string CoverUrl { get; set; }
        public int Quantity { get; set; }
        public decimal? Price { get; set; }
        public string Type { get; set; }
    }
}