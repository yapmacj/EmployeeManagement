using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Data;
using EmployeeManagement.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;




namespace EmployeeManagement.Controllers
{
    public class TBLanasayfaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TBLanasayfaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Çalışanları Listeleme (Alfabetik sırayla ve arama ile)
        public async Task<IActionResult> Index(string searchString)
{
    List<TBLanasayfa> employeeList = new List<TBLanasayfa>();

    try
    {
        var employees = from e in _context.TBLanasayfa
                        select e;

        if (!string.IsNullOrEmpty(searchString))
        {
            employees = employees.Where(e => e.Name.Contains(searchString));
        }

        employees = employees.OrderBy(e => e.Name);
        employeeList = await employees.ToListAsync();
    }
    catch (Exception ex)
    {
        // Veritabanı bağlantısı yoksa veya başka bir hata varsa, boş listeyi döndür.
        // Hata loglamak için burada loglama yapabilirsiniz.
        employeeList = new List<TBLanasayfa>();
    }

    return View(employeeList);
}


        // Yeni Çalışan Ekleme - GET
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // Yeni Çalışan Ekleme - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name, Unit, Phone, DecPhone, Fax, GSM")] TBLanasayfa employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        // Çalışan Düzenleme - GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(string nameFilter, string unitFilter, string phoneFilter, string decPhoneFilter, string faxFilter, string gsmFilter)
{
    var employees = from e in _context.TBLanasayfa
                    select e;

    // Filtreleme işlemleri
    if (!string.IsNullOrEmpty(nameFilter))
    {
        employees = employees.Where(e => e.Name.Contains(nameFilter));
    }
    if (!string.IsNullOrEmpty(unitFilter))
    {
        employees = employees.Where(e => e.Unit.Contains(unitFilter));
    }
    if (!string.IsNullOrEmpty(phoneFilter))
    {
        employees = employees.Where(e => e.Phone.Contains(phoneFilter));
    }
    if (!string.IsNullOrEmpty(decPhoneFilter))
    {
        employees = employees.Where(e => e.DecPhone.Contains(decPhoneFilter));
    }
    if (!string.IsNullOrEmpty(faxFilter))
    {
        employees = employees.Where(e => e.Fax.Contains(faxFilter));
    }
    if (!string.IsNullOrEmpty(gsmFilter))
    {
        employees = employees.Where(e => e.GSM.Contains(gsmFilter));
    }

    employees = employees.OrderBy(e => e.Name);

    return View(await employees.ToListAsync());
}


        // Çalışan Düzenleme - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id, Name, Unit, Phone, DecPhone, Fax, GSM")] TBLanasayfa employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        // Çalışan Silme - GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.TBLanasayfa
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // Çalışan Silme - POST
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.TBLanasayfa.FindAsync(id);
            _context.TBLanasayfa.Remove(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.TBLanasayfa.Any(e => e.Id == id);
        }
    }
}
