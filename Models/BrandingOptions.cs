namespace PSSMS.Models
{
    public class BrandingOptions
    {
        public const string SectionName = "Branding";

        public string AppName { get; set; } = "SaaS App";
        public string CompanyName { get; set; } = "Company";
        public string SupportEmail { get; set; } = "support@company.com";
        public string WebsiteUrl { get; set; } = "#";
        public string PrimaryColor { get; set; } = "#0078d4";
        public string SecondaryColor { get; set; } = "#106ebe";
        public string LogoUrl { get; set; } = "/images/logo.png";
        public string SuccessRedirectUrl { get; set; } = "#";
        public string SuccessButtonText { get; set; } = "Get Started";
        public string SuccessMessage { get; set; } = "Your subscription is now active and ready to use.";
    }
}
