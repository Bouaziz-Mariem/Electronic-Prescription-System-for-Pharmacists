using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetExam.Models
{
    public class OrdonnanceMedicament
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int QuantitePrescrite { get; set; }
        public int IdOrdonnance { get; set; }
        [ForeignKey("IdOrdonnance")]
        public virtual Ordonnance Ordonnance { get; set; }
        public int IdMedicament { get; set; }
        [ForeignKey("IdMedicament")]
        public virtual Medicament Medicament { get; set; }
    }

}
