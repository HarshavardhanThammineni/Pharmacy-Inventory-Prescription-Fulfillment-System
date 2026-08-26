using System.ComponentModel.DataAnnotations;

namespace PharmaApplication.ViewModels
{
    public class PrescriptionCreateViewModel
    {
        [Required]
        public string PatientName { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }

        public List<PrescriptionItemViewModel> Items { get; set; }
    }
}
