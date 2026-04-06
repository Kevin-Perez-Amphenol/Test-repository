using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;
using WebApplication3.ViewModels;

namespace WebApplication3.Controllers
{
    public class ProductionDashboardController : Controller
    {
        private readonly AppDbContext _context;

        public ProductionDashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> TableOnly([FromQuery] ProductionSearchVm vm)
        {
            if (vm.Page <= 0)
                vm.Page = 1;

            vm.PageSize = 15;

            var data = _context.ProductionRecords
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(vm.SourceFile))
                data = data.Where(x => x.SourceFile.Contains(vm.SourceFile));

            if (!string.IsNullOrWhiteSpace(vm.TestResults))
                data = data.Where(x => x.TestResults != null && x.TestResults.Contains(vm.TestResults));

            if (!string.IsNullOrWhiteSpace(vm.ReadingType))
                data = data.Where(x => x.ReadingType != null && x.ReadingType.Contains(vm.ReadingType));

            if (vm.FromDate.HasValue)
                data = data.Where(x => x.TestDate >= vm.FromDate.Value.Date);

            if (vm.ToDate.HasValue)
                data = data.Where(x => x.TestDate <= vm.ToDate.Value.Date);

            vm.TotalCount = await data.CountAsync();
            vm.PassCount = await data.CountAsync(x => x.TestResults != null && x.TestResults.ToUpper() == "PASS");
            vm.FailCount = await data.CountAsync(x => x.TestResults != null && x.TestResults.ToUpper() == "FAIL");

            vm.LatestFile = await data
                .OrderByDescending(x => x.ImportedAt)
                .Select(x => x.SourceFile)
                .FirstOrDefaultAsync();

            vm.TotalPages = (int)Math.Ceiling(vm.TotalCount / (double)vm.PageSize);
            if (vm.TotalPages == 0)
                vm.TotalPages = 1;

            if (vm.Page > vm.TotalPages)
                vm.Page = vm.TotalPages;

            vm.Items = await data
                .OrderByDescending(x => x.TestDate)
                .ThenByDescending(x => x.TestTime)
                .Skip((vm.Page - 1) * vm.PageSize)
                .Take(vm.PageSize)
                .ToListAsync();

            return View(vm);
        }
    }
}