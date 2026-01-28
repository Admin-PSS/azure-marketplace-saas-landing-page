using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSSMS.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SubscriptionId { get; set; } = ""; // From Microsoft Marketplace

        [Required]
        public string UserId { get; set; } = ""; // Links to AspNetUsers

        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }="";

        [Required]
        public string PlanId { get; set; } = "";


        public string PlanName { get; set; } = "";


        [Required]
        public string Status { get; set; } = "";  // Active, Suspended, Cancelled

        public DateTime ActivatedAt { get; set; } = DateTime.UtcNow;


        public DateTime? ExpiresAt { get; set; }= null;

        public DateTime? CancelledAt { get; set; }= null;

        // Marketplace details
        public string OfferId { get; set; } = "";
        public int Quantity { get; set; }= 0;

        // Beneficiary info (who gets the subscription)
        public string BeneficiaryTenantId { get; set; } = "";
        public string BeneficiaryObjectId { get; set; } = "";

        // Purchaser info (who bought it)
        public string PurchaserTenantId { get; set; } = "";
        public string PurchaserObjectId { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
