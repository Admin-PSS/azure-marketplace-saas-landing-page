using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace PSSMS.Services
{
    public class MarketplaceService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public MarketplaceService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Get Azure AD token for Marketplace API using client credentials flow
        /// </summary>
        private async Task<string> GetMarketplaceAccessToken()
        {
            var tenantId = _configuration["AzureAd:TenantId"];
            var clientId = _configuration["AzureAd:BackendApp:ClientId"];
            var clientSecret = _configuration["AzureAd:BackendApp:ClientSecret"];
            var scope = _configuration["AzureAd:BackendApp:MarketplaceScope"];

            var tokenEndpoint = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token";

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", clientId ?? ""),
                new KeyValuePair<string, string>("client_secret", clientSecret ?? ""),
                new KeyValuePair<string, string>("scope", scope ?? ""),
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            });

            var response = await _httpClient.PostAsync(tokenEndpoint, content);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(result);

            return tokenResponse?.AccessToken ?? throw new InvalidOperationException("Failed to get access token");
        }

        /// <summary>
        /// Resolve marketplace token to get subscription details
        /// </summary>
        public async Task<SubscriptionDetails> ResolveToken(string marketplaceToken)
        {
            var accessToken = await GetMarketplaceAccessToken();

            var request = new HttpRequestMessage(HttpMethod.Post,
                "https://marketplaceapi.microsoft.com/api/saas/subscriptions/resolve?api-version=2018-08-31");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Add("x-ms-marketplace-token", marketplaceToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<SubscriptionDetails>(result)
                ?? throw new InvalidOperationException("Failed to resolve token");
        }

        /// <summary>
        /// Activate subscription in Microsoft Marketplace
        /// </summary>
        public async Task<bool> ActivateSubscription(string subscriptionId, string planId)
        {
            var accessToken = await GetMarketplaceAccessToken();

            var request = new HttpRequestMessage(HttpMethod.Post,
                $"https://marketplaceapi.microsoft.com/api/saas/subscriptions/{subscriptionId}/activate?api-version=2018-08-31");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = new StringContent(
                JsonConvert.SerializeObject(new { planId = planId }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Get subscription details from Marketplace
        /// </summary>
        public async Task<SubscriptionDetails> GetSubscription(string subscriptionId)
        {
            var accessToken = await GetMarketplaceAccessToken();

            var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://marketplaceapi.microsoft.com/api/saas/subscriptions/{subscriptionId}?api-version=2018-08-31");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<SubscriptionDetails>(result)
                ?? throw new InvalidOperationException("Failed to get subscription");
        }
    }

    #region API Response Models

    public class TokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = "";

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }
    }

    public class SubscriptionDetails
    {
        [JsonProperty("id")]
        public string Id { get; set; } = "";

        [JsonProperty("subscriptionName")]
        public string SubscriptionName { get; set; } = "";

        [JsonProperty("offerId")]
        public string OfferId { get; set; } = "";

        [JsonProperty("planId")]
        public string PlanId { get; set; } = "";

        [JsonProperty("planName")]
        public string PlanName { get; set; } = "";

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("beneficiary")]
        public Beneficiary Beneficiary { get; set; } = new();

        [JsonProperty("purchaser")]
        public Purchaser Purchaser { get; set; } = new();

        [JsonProperty("saasSubscriptionStatus")]
        public string Status { get; set; } = "";
    }

    public class Beneficiary
    {
        [JsonProperty("emailId")]
        public string EmailId { get; set; } = "";

        [JsonProperty("objectId")]
        public string ObjectId { get; set; } = "";

        [JsonProperty("tenantId")]
        public string TenantId { get; set; } = "";
    }

    public class Purchaser
    {
        [JsonProperty("emailId")]
        public string EmailId { get; set; } = "";

        [JsonProperty("objectId")]
        public string ObjectId { get; set; } = "";

        [JsonProperty("tenantId")]
        public string TenantId { get; set; } = "";
    }

    #endregion
}
