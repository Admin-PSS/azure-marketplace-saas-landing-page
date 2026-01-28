using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PSSMS.Data;

namespace PSSMS.Pages.Api
{
    [IgnoreAntiforgeryToken]
    public class WebhookModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WebhookModel> _logger;

        public WebhookModel(ApplicationDbContext context, ILogger<WebhookModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // 1. Validate webhook authorization token
                var authHeader = Request.Headers["Authorization"].ToString();
                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                {
                    _logger.LogWarning("Webhook received without authorization header");
                    return new UnauthorizedResult();
                }

                var token = authHeader.Substring("Bearer ".Length).Trim();
                if (!ValidateWebhookToken(token))
                {
                    _logger.LogWarning("Webhook received with invalid token");
                    return new UnauthorizedResult();
                }

                // 2. Read the raw body
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();

                _logger.LogInformation($"Webhook received: {body}");

                var webhookEvent = JsonConvert.DeserializeObject<WebhookEvent>(body);

                // Process based on action
                switch (webhookEvent.Action)
                {
                    case "Unsubscribe":
                        await HandleUnsubscribe(webhookEvent.SubscriptionId);
                        break;

                    case "ChangePlan":
                        await HandleChangePlan(webhookEvent.SubscriptionId, webhookEvent.PlanId);
                        break;

                    case "ChangeQuantity":
                        await HandleChangeQuantity(webhookEvent.SubscriptionId, webhookEvent.Quantity);
                        break;

                    case "Suspend":
                        await HandleSuspend(webhookEvent.SubscriptionId);
                        break;

                    case "Reinstate":
                        await HandleReinstate(webhookEvent.SubscriptionId);
                        break;
                }

                return new OkResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook");
                return new StatusCodeResult(500);
            }
        }

        private async Task HandleUnsubscribe(string subscriptionId)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId);

            if (subscription != null)
            {
                subscription.Status = "Cancelled";
                subscription.CancelledAt = DateTime.UtcNow;
                subscription.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Subscription cancelled: {subscriptionId}");
            }
        }

        private async Task HandleChangePlan(string subscriptionId, string newPlanId)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId);

            if (subscription != null)
            {
                subscription.PlanId = newPlanId;
                subscription.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Plan changed for subscription {subscriptionId} to {newPlanId}");
            }
        }

        private async Task HandleChangeQuantity(string subscriptionId, int newQuantity)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId);

            if (subscription != null)
            {
                subscription.Quantity = newQuantity;
                subscription.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Quantity changed for subscription {subscriptionId} to {newQuantity}");
            }
        }

        private async Task HandleSuspend(string subscriptionId)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId);

            if (subscription != null)
            {
                subscription.Status = "Suspended";
                subscription.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Subscription suspended: {subscriptionId}");
            }
        }

        private async Task HandleReinstate(string subscriptionId)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId);

            if (subscription != null)
            {
                subscription.Status = "Active";
                subscription.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Subscription reinstated: {subscriptionId}");
            }
        }

        /// <summary>
        /// Validate webhook JWT token from Microsoft Marketplace
        /// </summary>
        private bool ValidateWebhookToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                // Check issuer - must be from Microsoft
                var issuer = jwtToken.Issuer;
                if (!issuer.StartsWith("https://sts.windows.net/") &&
                    !issuer.StartsWith("https://login.microsoftonline.com/"))
                {
                    _logger.LogWarning($"Invalid webhook token issuer: {issuer}");
                    return false;
                }

                // Check token expiration
                var exp = jwtToken.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
                if (!string.IsNullOrEmpty(exp))
                {
                    var expirationTime = DateTimeOffset.FromUnixTimeSeconds(long.Parse(exp));
                    if (expirationTime < DateTimeOffset.UtcNow)
                    {
                        _logger.LogWarning("Webhook token expired");
                        return false;
                    }
                }

                // Check audience - should be marketplace resource
                var expectedAudience = "20e940b3-4c77-4b0b-9a53-9e16a1b010a7";
                if (!jwtToken.Audiences.Any(a => a.Contains(expectedAudience)))
                {
                    _logger.LogWarning($"Invalid webhook token audience");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating webhook token");
                return false;
            }
        }
    }

    public class WebhookEvent
    {
        [JsonProperty("action")]
        public string Action { get; set; }= ""; // Unsubscribe, ChangePlan, ChangeQuantity, Suspend, Reinstate

        [JsonProperty("subscriptionId")]
        public string SubscriptionId { get; set; }= "";

        [JsonProperty("planId")]
        public string PlanId { get; set; }= "";

        [JsonProperty("quantity")]
        public int Quantity { get; set; }= 0;
    }
}
