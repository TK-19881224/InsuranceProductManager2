using System.Linq;
using System.Threading.Tasks;
using InsuranceProductManager2.Data;
using InsuranceProductManager2.Models;
using InsuranceProductManager2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Controllers
{
    public class LifeInsuranceMvcController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPremiumCalculator _calculator;

        public LifeInsuranceMvcController(AppDbContext context, IPremiumCalculator calculator)
        {
            _context = context;
            _calculator = calculator;
        }

        // 顧客一覧を取得して保険料シミュレーション画面を表示
        [HttpGet]
        public async Task<IActionResult> SimulatePremium()
        {
            var customers = await _context.Customers.ToListAsync();
            ViewBag.Customers = customers;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CalculatePremium(PremiumSimulationInput input)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c =>
                c.CustomerId == input.CustomerId
            );
            if (customer == null)
                return NotFound("顧客が見つかりません。");

            var lifeInsurancePolicy = new LifeInsurancePolicy
            {
                CustomerId = input.CustomerId,
                CoverageAmount = input.CoverageAmount,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
            };

            // 保険料を計算
            var result = _calculator.CalculatePremium(customer, lifeInsurancePolicy);

            // DBに保存
            var entity = new PremiumCalculationResult
            {
                CustomerId = customer.CustomerId,
                CoverageAmount = result.CoverageAmount,
                AnnualPremium = result.AnnualPremium,
                BaseRate = result.BaseRate,
                AgeFactor = result.AgeFactor,
                GenderFactor = result.GenderFactor,
                TermFactor = result.TermFactor,
                StartDate = result.StartDate,
                EndDate = result.EndDate,
                CalculatedAt = DateTime.Now,
            };
            _context.PremiumCalculationResults.Add(entity);
            await _context.SaveChangesAsync();

            // 結果をビューに渡す
            ViewBag.Customer = customer;
            ViewBag.Policy = lifeInsurancePolicy;
            return View("SimulatePremiumResult", result);
        }

        // 結果表示用ビュー
        [HttpGet]
        public async Task<IActionResult> SimulationResult()
        {
            var results = await _context
                .PremiumCalculationResults.Include(r => r.Customer) // 顧客情報も取得
                .ToListAsync();
            return View(results);
        }

        // シミュレーション履歴一覧
        [HttpGet]
        public async Task<IActionResult> SimulationHistory()
        {
            var history = await _context
                .PremiumCalculationResults.Include(r => r.Customer) // 顧客情報を JOIN するなら navigation property 追加が望ましい
                .OrderByDescending(r => r.CalculatedAt)
                .ToListAsync();

            return View(history);
        }
    }
}
