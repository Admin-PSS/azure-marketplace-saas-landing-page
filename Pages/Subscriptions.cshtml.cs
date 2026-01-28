using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PSSMS.Data;
using PSSMS.Models;

namespace PSSMS.Pages
{
    public class SubscriptionsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BrandingOptions Branding { get; }
        public List<Subscription> Subscriptions { get; set; } = new();
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int SuspendedCount { get; set; }
        public int CancelledCount { get; set; }

        // Filter properties
        public string? StatusFilter { get; set; }
        public string? SearchTerm { get; set; }

        public SubscriptionsModel(
            ApplicationDbContext context,
            IOptions<BrandingOptions> brandingOptions)
        {
            _context = context;
            Branding = brandingOptions.Value;
        }

        public async Task OnGetAsync(string? status, string? search)
        {
            StatusFilter = status;
            SearchTerm = search;

            // Get counts
            TotalCount = await _context.Subscriptions.CountAsync();
            ActiveCount = await _context.Subscriptions.CountAsync(s => s.Status == "Active");
            SuspendedCount = await _context.Subscriptions.CountAsync(s => s.Status == "Suspended");
            CancelledCount = await _context.Subscriptions.CountAsync(s => s.Status == "Cancelled");

            // Build query
            var query = _context.Subscriptions.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(s => s.Status == status);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s =>
                    s.UserEmail.Contains(search) ||
                    s.SubscriptionId.Contains(search) ||
                    s.PlanName.Contains(search));
            }

            Subscriptions = await query
                .OrderByDescending(s => s.CreatedAt)
                .Take(100)
                .ToListAsync();
        }
    }
}
