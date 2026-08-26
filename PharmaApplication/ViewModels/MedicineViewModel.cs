using System.ComponentModel.DataAnnotations;
using System.Data.SqlTypes;

namespace PharmaApplication.ViewModels
{
    public class MedicineViewModel
    {
        public int MedicineId   { get; set; }

        [Required]
        public string Name  { get; set; }=string.Empty;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int SupplierId   { get; set; }

        [Required]
        public DateTime ManufacturedDate { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        public decimal UnitPrice { get; set; } 

        [Required]
        public int StockQuantity { get; set; }

        [Required]
        public string Description {  get; set; } = string.Empty;

        // for display purpose (Join with category)
        public string? CategoryName { get; set; }

        public string? SupplierName { get; set; }
        public bool IsActive { get; set; }

       
    }

}
