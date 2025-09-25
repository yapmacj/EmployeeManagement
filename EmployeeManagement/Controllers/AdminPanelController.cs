using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagement.Controllers
{
    public class AdminPanelController : Controller
    {
        // Geçici listeyi simüle ediyoruz
        private static List<TBLanasayfa> _employees = new List<TBLanasayfa>
        {
            new TBLanasayfa {Id = 1, Name = "Ali Veli", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa {Id = 2, Name = "Ay Yılma", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
            new TBLanasayfa {Id = 3, Name = "Al Vei", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa {Id = 4, Name = "şe Ymaz", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
            new TBLanasayfa {Id = 5, Name = " Veli", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa {Id = 6, Name = "z", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
            new TBLanasayfa {Id = 7, Name = "Ali", Unit = "Muhasebe", Phone = "123456", DecPhone = "789012", Fax = "345678", GSM = "5551234" },
            new TBLanasayfa {Id = 8, Name = "Amaz", Unit = "İK", Phone = "654321", DecPhone = "987654", Fax = "876543", GSM = "5555678" },
        };

        public IActionResult Index()
        {
            // Çalışan listesini görüntülüyoruz
            return View(_employees);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TBLanasayfa employee)
        {
            if (ModelState.IsValid)
            {
                // Yeni çalışanı listeye ekliyoruz
                employee.Id = _employees.Max(e => e.Id) + 1; // ID'yi otomatik olarak artırıyoruz
                _employees.Add(employee);
                return RedirectToAction("Index");
            }
            return View(employee);
        }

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
            return PartialView("_EmployeeTablePartialAdmin", filteredEmployees.ToList());
        }

        public IActionResult Edit(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpPost]
        public IActionResult Edit(TBLanasayfa updatedEmployee)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == updatedEmployee.Id);
            if (employee != null && ModelState.IsValid)
            {
                employee.Name = updatedEmployee.Name;
                employee.Unit = updatedEmployee.Unit;
                employee.Phone = updatedEmployee.Phone;
                employee.DecPhone = updatedEmployee.DecPhone;
                employee.Fax = updatedEmployee.Fax;
                employee.GSM = updatedEmployee.GSM;
                return RedirectToAction("Index");
            }
            return View(updatedEmployee);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                _employees.Remove(employee);
            }
            return RedirectToAction("Index");
        }
        
    }
    
}
