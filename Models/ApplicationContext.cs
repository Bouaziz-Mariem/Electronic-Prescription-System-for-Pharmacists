using Microsoft.EntityFrameworkCore;

namespace ProjetExam.Models
{
    public class ApplicationContext :DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) :base(options)
        {

        }
        public DbSet<Pharmacien> Pharmaciens { get; set; }
        public DbSet<Ordonnance> Ordonnances { get; set; }
        public DbSet<Medicament> Medicaments { get; set; }
        public DbSet<OrdonnanceMedicament> OrdonnanceMedicaments { get; set; }
        public DbSet<Patient> Patients { get; set; }
    }
}
