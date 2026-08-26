using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PharmaComponents.Models
{
    public class Medicine
    {
        [Key]
        public int MedicineId { get; set; }

        [Required(ErrorMessage = "Medicine Name should not be empty")]
        [MaxLength(50, ErrorMessage = "Invalid Medicine Name")]
        [MinLength(3, ErrorMessage = "Invalid Medicine Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Manufactured date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Manufactured Date")]
        public DateTime ManufacturedDate { get; set; }

        [Required(ErrorMessage = "Expiry date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }

        [Required]
        [Range(0.01,100000,ErrorMessage= "Unit price must be greater than zero")]
        [Column(TypeName ="decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Required]  
        [Range(0,10000, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set;  }


        [Required(ErrorMessage = "Medicine description is required")]
        [StringLength(1000, MinimumLength = 10,
          ErrorMessage = "Description must be between 10 and 1000 characters")]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = false;

        //Navigation Property -> helps to access category details
        public Category? Category { get; set; }

        public Supplier? Supplier { get; set; }


    }
}
