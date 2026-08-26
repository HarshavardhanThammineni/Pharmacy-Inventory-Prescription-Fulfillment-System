using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaComponents.Models
{
    public class StockMovement
    {
        [Key]
        public int StockMovementId { get; set; }

        [Required]
        public int MedicineId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [StringLength(10)]
        public string MovementType { get; set; } = "OUT"; // IN / OUT

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? InvoiceId { get; set; }

        [ForeignKey("MedicineId")]
        public Medicine? Medicine { get; set; }

        [ForeignKey("InvoiceId")]
        public Invoice? Invoice { get; set; }
    }
}