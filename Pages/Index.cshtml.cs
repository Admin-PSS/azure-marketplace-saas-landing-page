using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PSSMS.Data;
using PSSMS.Models;

namespace PSSMS.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BrandingOptions Branding { get; }
        public int TotalSubscriptions { get; set; }
        public int ActiveSubscriptions { get; set; }
        public int ThisMonthActivations { get; set; }
        public List<Subscription> RecentSubscriptions { get; set; } = new();

        public IndexModel(
            ApplicationDbContext context,
            IOptions<BrandingOptions> brandingOptions)
        {
            _context = context;
            Branding = brandingOptions.Value;
        }

        public async Task OnGetAsync()
        {
            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

            TotalSubscriptions = await _context.Subscriptions.CountAsync();
            ActiveSubscriptions = await _context.Subscriptions.CountAsync(s => s.Status == "Active");
            ThisMonthActivations = await _context.Subscriptions
                .CountAsync(s => s.ActivatedAt >= startOfMonth);

            RecentSubscriptions = await _context.Subscriptions
                .OrderByDescending(s => s.CreatedAt)
                .Take(5)
                .ToListAsync();
        }
    }
}
