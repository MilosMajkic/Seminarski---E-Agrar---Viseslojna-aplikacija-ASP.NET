using System.ComponentModel.DataAnnotations;

namespace MvcUI.Models
{
    public class ParcelaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100)]
        [Display(Name = "Naziv parcele")]
        public string Naziv { get; set; }

        [Required(ErrorMessage = "Površina je obavezna.")]
        [Range(0.01, 100000, ErrorMessage = "Površina mora biti > 0.")]
        [Display(Name = "Površina (ha)")]
        public decimal Povrsina { get; set; }

       
    }
}
