using System.ComponentModel.DataAnnotations;

namespace PharmaApplication.ViewModels
{
    public class SupplierViewModel
    {
        public int SupplierId { get; set; }

        [Required]
       
        public string SupplierName { get; set; } = string.Empty;

        // Contact Info

        [Required]
       
        public string AddressLine1 { get; set; } = string.Empty;

        
        public string AddressLine2 { get; set; } = string.Empty;

        [Required]
      
        public string District { get; set; } = string.Empty;

        [Required]
      
        public string State { get; set; } = string.Empty;

        [Required]
        
        public string Country { get; set; } = string.Empty;

        [Required]
      
        public long Pincode { get; set; }

        public bool IsActive { get; set; }

    }
}
