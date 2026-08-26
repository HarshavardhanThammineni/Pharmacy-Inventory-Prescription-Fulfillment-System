using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace PharmaComponents.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Supplier Name should not be empty")]
        [MaxLength(50, ErrorMessage = "Invalid Supplier Name")]
        [MinLength(3, ErrorMessage = "Invalid Supplier Name")]
        public string SupplierName { get; set; } = string.Empty;

        // Contact Info

        [Required(ErrorMessage="Address Line 1 is required")]
        [StringLength(100,ErrorMessage = "Address Line 1 cannot exceed 100 characters")]
        [Display(Name ="Address Line 1")]
        public string AddressLine1  { get; set; }=string.Empty;

        [StringLength(100, ErrorMessage = "Address Line 2 cannot exceed 100 characters")]
        [Display(Name = "Address Line 2")]
        public string AddressLine2 {  get; set; }=string.Empty;

        [Required(ErrorMessage = "District is required")]
        [StringLength(50)]
        public string District {  get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required")]
        [StringLength(50)]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required")]
        [StringLength(50)]
        public string Country { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pincode is required")]
        [Range(100000, 999999, ErrorMessage = "Pincode must be a 6-digit number")]
        public long Pincode {  get; set; }

        public bool IsActive { get; set; } = false;


    }
}
