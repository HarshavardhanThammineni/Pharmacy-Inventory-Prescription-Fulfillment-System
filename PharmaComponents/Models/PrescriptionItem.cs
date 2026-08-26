using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PharmaComponents.Models
{
    public class PrescriptionItem
    {
        [Key]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Prescription ID is required")]
        public int PrescriptionId { get; set; }

        public string MedicineName  { get; set; }

        [Required(ErrorMessage = "Medicine selection is required")]
        public int MedicineId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
        public int Quantity { get; set; }

        //  Navigation Properties
        [ForeignKey("PrescriptionId")]
        public Prescription? Prescription { get; set; }

        //[ForeignKey("MedicineId")]
        //public Medicine? Medicine { get; set; }


        
    }
}
