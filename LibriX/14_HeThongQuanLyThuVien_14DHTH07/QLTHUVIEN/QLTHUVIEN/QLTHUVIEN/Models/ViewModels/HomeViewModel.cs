using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTHUVIEN.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Books> LatestBooks { get; set; }
        public List<Books> MostBorrowedBooks { get; set; }
        public List<Announcements> Announcements { get; set; }
    }
}