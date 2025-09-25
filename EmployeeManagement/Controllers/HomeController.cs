// // using System.Linq;
// // using Microsoft.AspNetCore.Mvc;
// // using EmployeeManagement.Models;
// // using System.Diagnostics;

// // namespace EmployeeManagement.Controllers
// // {
// //     public class HomeController : Controller
// //     {
// //         private readonly ILogger<HomeController> _logger;
// //         private readonly ApplicationDbContext _context; // Veritabanı bağlamı eklenmiştir

// //         public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
// //         {
// //             _logger = logger;
// //             _context = context; // Bağlam başlatılıyor
// //         }

// //         public IActionResult Index()
// //         {
// //             var employees = _context.TBLanasayfa.ToList(); // Başlangıçta tüm verileri çekiyor
// //             return View(employees);
// //         }

// using System.Diagnostics;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using EmployeeManagement.Models;
// using System.Collections.Generic;
// using System.Linq;

// namespace EmployeeManagement.Controllers
// {
//     public class HomeController : Controller
//     {
//         private readonly ILogger<HomeController> _logger;

//         // Test için sahte veri oluşturma
//         private List<TBLanasayfa> _employees = new List<TBLanasayfa>
//         {
//             new TBLanasayfa { Name = "Ali Veli", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
//             new TBLanasayfa { Name = "Ayşe Yılmaz", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
//             // Ek test verileri ekleyebilirsiniz
//         };

//         public HomeController(ILogger<HomeController> logger)
//         {
//             _logger = logger;
//         }

//         public IActionResult Index()
//         {
//             // Başlangıçta tüm sahte veriyi gönderiyor
//             return View(_employees);
//         }



//         // Filtreleme için yeni action metodu
//         public IActionResult Filter(string nameFilter, string unitFilter, string phoneFilter, string decPhoneFilter, string faxFilter, string gsmFilter)
//         {
//             var filteredEmployees = _context.TBLanasayfa.AsQueryable();

//             // Filtreleme işlemleri
//             if (!string.IsNullOrEmpty(nameFilter))
//                 filteredEmployees = filteredEmployees.Where(e => e.Name.Contains(nameFilter));

//             if (!string.IsNullOrEmpty(unitFilter))
//                 filteredEmployees = filteredEmployees.Where(e => e.Unit.Contains(unitFilter));

//             if (!string.IsNullOrEmpty(phoneFilter))
//                 filteredEmployees = filteredEmployees.Where(e => e.Phone.Contains(phoneFilter));

//             if (!string.IsNullOrEmpty(decPhoneFilter))
//                 filteredEmployees = filteredEmployees.Where(e => e.DecPhone.Contains(decPhoneFilter));

//             if (!string.IsNullOrEmpty(faxFilter))
//                 filteredEmployees = filteredEmployees.Where(e => e.Fax.Contains(faxFilter));

//             if (!string.IsNullOrEmpty(gsmFilter))
//                 filteredEmployees = filteredEmployees.Where(e => e.GSM.Contains(gsmFilter));

//             // Kısmi görünümü döndürme
//             return PartialView("_EmployeeTablePartial", filteredEmployees.ToList());
//         }

//         public IActionResult Privacy()
//         {
//             return View();
//         }

//         [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//         public IActionResult Error()
//         {
//             return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//         }
//     }
// }



using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using EmployeeManagement.Models;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // Test için sahte veri oluşturma
        private List<TBLanasayfa> _employees = new List<TBLanasayfa>
        {
            new TBLanasayfa { Name = "Ali Veli", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa { Name = "Ay Yılma", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
            new TBLanasayfa { Name = "Al Vei", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa { Name = "şe Ymaz", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
            new TBLanasayfa { Name = " Veli", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa { Name = "z", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
            new TBLanasayfa { Name = "Ali", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa { Name = "Amaz", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
            // Ek test verileri ekleyebilirsiniz
        };

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Başlangıçta tüm sahte veriyi gönderiyor
            return View(_employees);
        }

        // Filtreleme için yeni action metodu
        public IActionResult Filter(string nameFilter, string unitFilter, string phoneFilter, string decPhoneFilter, string faxFilter, string gsmFilter)
        {
            var filteredEmployees = _employees.AsQueryable();

            // Filtreleme işlemleri
            if (!string.IsNullOrEmpty(nameFilter))
                filteredEmployees = filteredEmployees.Where(e => e.Name.Contains(nameFilter));

            if (!string.IsNullOrEmpty(unitFilter))
                filteredEmployees = filteredEmployees.Where(e => e.Unit.Contains(unitFilter));

            if (!string.IsNullOrEmpty(phoneFilter))
                filteredEmployees = filteredEmployees.Where(e => e.Phone.Contains(phoneFilter));

            if (!string.IsNullOrEmpty(decPhoneFilter))
                filteredEmployees = filteredEmployees.Where(e => e.DecPhone.Contains(decPhoneFilter));

            if (!string.IsNullOrEmpty(faxFilter))
                filteredEmployees = filteredEmployees.Where(e => e.Fax.Contains(faxFilter));

            if (!string.IsNullOrEmpty(gsmFilter))
                filteredEmployees = filteredEmployees.Where(e => e.GSM.Contains(gsmFilter));
     
            // Kısmi görünümü döndürme
            return PartialView("_EmployeeTablePartial", filteredEmployees.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
