using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ProjetExam.Models
{
    public class Patient
    {
        [Key]
        public int IdPatient { get; set; }

        [Required]
        [StringLength(50)]
        public string Nom { get; set; }

        [Required]
        [StringLength(50)]
        public string Prenom { get; set; }

        [Required]
        public DateTime DateNaissance { get; set; }

        [Required]
        [StringLength(50)]
        public string Adresse { get; set; }
        public int IdOrdonnance { get; set; }
        [ForeignKey("IdOrdonnance")]
        public virtual Ordonnance Ordonnance { get; set; }
    }
}
