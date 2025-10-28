using InsuranceProductManager2.Data;
using InsuranceProductManager2.Models;
using InsuranceProductManager2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Controllers
{
    public class FireInsuranceMvcController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IFirePremiumCalculator _calculator;

        public FireInsuranceMvcController(AppDbContext context, IFirePremiumCalculator calculator)
        {
            _context = context;
            _calculator = calculator;
        }

        [HttpGet]
        public async Task<IActionResult> SimulateFirePremium()
        {
            var customers = await _context.Customers.ToListAsync();
            ViewBag.Customers = customers;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CalculatePremium(FirePremiumSimulationInput input)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c =>
                c.CustomerId == input.CustomerId
            );
            if (customer == null)
                return NotFound("顧客が見つかりません。");

            var firePolicy = new FireInsurancePolicy
            {
                CustomerId = input.CustomerId,
                CoverageAmount = input.CoverageAmount,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
                BuildingType = input.BuildingType,
                RiskZone = input.RiskZone,
            };

            var result = _calculator.CalculatePremium(customer, firePolicy);

            _context.Set<FirePremiumCalculationResult>().Add(result);
            await _context.SaveChangesAsync();

            ViewBag.Customer = customer;
            ViewBag.Policy = firePolicy;
            return View("SimulateFirePremiumResult", result);
        }

        [HttpGet]
        public async Task<IActionResult> FireSimulationHistory()
        {
            var history = await _context
                .Set<FirePremiumCalculationResult>()
                .Include(r => r.Customer)
                .OrderByDescending(r => r.CalculatedAt)
                .ToListAsync();

            return View(history);
        }
    }
}
