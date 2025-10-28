using InsuranceProductManager2.Data;
using InsuranceProductManager2.Models;
using InsuranceProductManager2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Controllers
{
    public class AutoInsuranceMvcController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IAutoPremiumCalculator _calculator;

        public AutoInsuranceMvcController(AppDbContext context, IAutoPremiumCalculator calculator)
        {
            _context = context;
            _calculator = calculator;
        }

        [HttpGet]
        public async Task<IActionResult> SimulateAutoPremium()
        {
            ViewBag.Customers = await _context.Customers.ToListAsync();
            return View(new AutoInsurancePolicy());
        }

        [HttpPost]
        public async Task<IActionResult> CalculatePremium(AutoPremiumSimulationInput input)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c =>
                c.CustomerId == input.CustomerId
            );
            if (customer == null)
                return NotFound("顧客が見つかりません。");

            var AutoPolicy = new AutoInsurancePolicy
            {
                CustomerId = input.CustomerId,
                CoverageAmount = input.CoverageAmount,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
            };

            var result = _calculator.CalculatePremium(customer, AutoPolicy);

            _context.Set<AutoPremiumCalculationResult>().Add(result);
            await _context.SaveChangesAsync();

            ViewBag.Customer = customer;
            ViewBag.Policy = AutoPolicy;
            return View("SimulateAutoPremiumResult", result);
        }

        [HttpGet]
        public async Task<IActionResult> AutoSimulationHistory()
        {
            var history = await _context
                .Set<AutoPremiumCalculationResult>()
                .Include(r => r.Customer)
                .OrderByDescending(r => r.CalculatedAt)
                .ToListAsync();

            return View(history);
        }
    }
}
