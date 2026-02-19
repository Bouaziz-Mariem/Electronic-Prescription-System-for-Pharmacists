using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetExam.Models
{
    public class Ordonnance
    {
        [Key]
        public int IdOrdonnance { get; set; }
        [Required]
        public DateTime Date { get; set; }
        



    }
}
