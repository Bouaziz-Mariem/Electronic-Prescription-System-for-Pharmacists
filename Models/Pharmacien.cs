using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ProjetExam.Models
{
    public class Pharmacien
    {
        [Key]
        public int IdPharmacien { get; set; }
        [Required]
        [StringLength(50)]
        public string Nom { get; set; }
        [Required]
        [StringLength(50)]
        public string Prenom { get; set; }
        [Required]
        [StringLength(50)]
        public string Email { get; set; }
        [Required]
        [StringLength(50)]
        public string Adresse { get; set; }
        public int IdOrdonnance { get; set; }
        [ForeignKey("IdOrdonnance")]
        public virtual Ordonnance Ordonnance { get; set; }
    }
}
