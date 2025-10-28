using InsuranceProductManager2.Data;
using InsuranceProductManager2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsuranceProductManager2.Controllers
{
    public class InsuranceMvcController : Controller
    {
        private readonly AppDbContext _context;

        public InsuranceMvcController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult AddCustomer()
        {
            return View(new Customer());
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(CustomerList));
        }

        [HttpGet]
        public async Task<IActionResult> CustomerList()
        {
            var customers = await _context.Customers.ToListAsync();
            return View(customers);
        }
    }
}