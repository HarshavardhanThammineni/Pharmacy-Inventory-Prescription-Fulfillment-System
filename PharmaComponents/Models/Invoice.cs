using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaComponents.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        [Required(ErrorMessage = "Prescription ID is required")]
        public int PrescriptionId { get; set; }

        [Required(ErrorMessage = "Total Amount is required")]
        [Range(0.01, 1000000, ErrorMessage = "Total Amount must be greater than zero")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Created Date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Invoice Date")]
        public DateTime CreatedDate { get; set; }

        [ForeignKey("PrescriptionId")]
        public Prescription? Prescription { get; set; }
    }
}