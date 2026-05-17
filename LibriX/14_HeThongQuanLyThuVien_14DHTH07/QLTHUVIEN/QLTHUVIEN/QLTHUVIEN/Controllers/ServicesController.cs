using System.Collections.Generic;
using System.Web.Mvc;

namespace QLTHUVIEN.Controllers
{
    public class ServicesController : Controller
    {
        public ActionResult Index()
        {
            var services = new List<ServiceViewModel>
            {
                new ServiceViewModel
                {
                    Title = "Mượn & Trả sách",
                    Description = "Dịch vụ mượn trả sách nhanh chóng, tiện lợi.",
                    Icon = "fa-book-open"
                },
                new ServiceViewModel
                {
                    Title = "Không gian đọc",
                    Description = "Không gian yên tĩnh, thoải mái cho việc đọc sách.",
                    Icon = "fa-couch"
                },
                new ServiceViewModel
                {
                    Title = "CSDL trực tuyến",
                    Description = "Truy cập các cơ sở dữ liệu học thuật.",
                    Icon = "fa-database"
                },
                new ServiceViewModel
                {
                    Title = "Tra cứu OPAC",
                    Description = "Hệ thống tra cứu tài liệu hiện đại.",
                    Icon = "fa-search"
                }
            };

            return View(services);
        }
    }

    public class ServiceViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
    }
}
