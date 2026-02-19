using System.ComponentModel.DataAnnotations;

namespace ProjetExam.Models
{
    public class Medicament
    {
        [Key]
        public int IdMedicament { get; set; }
        [Required]
        [StringLength(100)]
        public string NomCommercial { get; set; }
        [Required]
        [StringLength(100)]
        public string Dosage { get; set; }
        [Required]
        public int QuantiteDispo { get; set; }

        
    }

}
