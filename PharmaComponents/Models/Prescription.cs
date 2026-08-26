using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PharmaComponents.Models
{
    public class Prescription
    {
        [Key]
        public int PrescriptionId { get; set; }

        [Required(ErrorMessage = "Doctor reference is required")]
        // Foreign Key
        public string DoctorId { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Patient name must be between 2 and 100 characters")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [RegularExpression("^(Male|Female|Other)$", ErrorMessage = "Invalid Gender selection")]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Prescription Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Created";

        // Navigation
        [ForeignKey("DoctorId")]
        public Users? Doctor { get; set; }

        public List<PrescriptionItem> Items { get; set; } 
    }
}