using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PharmaComponents.Models
{
    public class Category
    {
        [Key]
        public int CategoryId {  get; set; }

        [Required(ErrorMessage = "Category Name should not be empty")]
        [MaxLength(50, ErrorMessage = "Invalid Category Name")]
        [MinLength(3, ErrorMessage = "Invalid Category Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Description cannot exceed 1000 characters")]
        [Display(Name = "Category Description")]
        public string Description { get; set; } =string.Empty;

        public bool IsActive { get; set; } = false;
    }
}
