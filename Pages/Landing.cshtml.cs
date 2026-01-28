using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PSSMS.Data;
using PSSMS.Models;
using PSSMS.Services;

namespace PSSMS.Pages
{
    public class LandingModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly MarketplaceService _marketplaceService;
        private readonly ILogger<LandingModel> _logger;

        public BrandingOptions Branding { get; }
        public bool IsSuccess { get; set; }
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; } = "";
        public string PlanName { get; set; } = "";
        public string UserEmail { get; set; } = "";

        public LandingModel(
            ApplicationDbContext context,
            MarketplaceService marketplaceService,
            ILogger<LandingModel> logger,
            IOptions<BrandingOptions> brandingOptions)
        {
            _context = context;
            _marketplaceService = marketplaceService;
            _logger = logger;
            Branding = brandingOptions.Value;
        }

        public async Task<IActionResult> OnGetAsync(string? token)
        {
            if (string.IsNullOrEmpty(token))
            {
                IsError = true;
                ErrorMessage = "No activation token provided. Please try again from Microsoft AppSource.";
                return Page();
            }

            try
            {
                _logger.LogInformation("Processing activation token");

                // 1. Resolve the marketplace token
                var subscriptionDetails = await _marketplaceService.ResolveToken(token);

                _logger.LogInformation("Token resolved. Subscription ID: {SubscriptionId}", subscriptionDetails.Id);

                // 2. Check if subscription already exists
                var existingSubscription = await _context.Subscriptions
                    .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionDetails.Id);

                if (existingSubscription != null)
                {
                    // Already activated
                    IsSuccess = true;
                    PlanName = existingSubscription.PlanName;
                    UserEmail = existingSubscription.UserEmail;
                    return Page();
                }

                // 3. Create new subscription record
                var subscription = new Subscription
                {
                    SubscriptionId = subscriptionDetails.Id,
                    UserId = subscriptionDetails.Beneficiary.ObjectId,
                    UserEmail = subscriptionDetails.Beneficiary.EmailId,
                    PlanId = subscriptionDetails.PlanId,
                    PlanName = subscriptionDetails.PlanName,
                    Status = "Active",
                    ActivatedAt = DateTime.UtcNow,
                    OfferId = subscriptionDetails.OfferId,
                    Quantity = subscriptionDetails.Quantity,
                    BeneficiaryTenantId = subscriptionDetails.Beneficiary.TenantId,
                    BeneficiaryObjectId = subscriptionDetails.Beneficiary.ObjectId,
                    PurchaserTenantId = subscriptionDetails.Purchaser.TenantId,
                    PurchaserObjectId = subscriptionDetails.Purchaser.ObjectId
                };

                _context.Subscriptions.Add(subscription);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Subscription saved to database: {Id}", subscription.Id);

                // 4. Activate in Microsoft Marketplace
                var activated = await _marketplaceService.ActivateSubscription(
                    subscriptionDetails.Id,
                    subscriptionDetails.PlanId
                );

                if (!activated)
                {
                    _logger.LogError("Failed to activate subscription in Marketplace");
                    IsError = true;
                    ErrorMessage = "Failed to activate subscription. Please contact support.";
                    return Page();
                }

                _logger.LogInformation("Subscription activated in Marketplace successfully");

                // 5. Success!
                IsSuccess = true;
                PlanName = subscription.PlanName;
                UserEmail = subscription.UserEmail;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating subscription");
                IsError = true;
                ErrorMessage = "An error occurred during activation. Please contact support.";
            }

            return Page();
        }
    }
}
