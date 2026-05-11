using Microsoft.EntityFrameworkCore;
using HospitalSystem.Infrastructure.Models;

namespace HospitalSystem.Infrastructure
{
    public class HospitalSystemContext : DbContext
    {
        public DbSet<PatientModel> Patients { get; set; }
        public DbSet<DoctorModel> Doctors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlite("Data Source=hospital.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<MedicalEntityModel>().ToTable("MedicalEntities");
            modelBuilder.Entity<PatientModel>().ToTable("Patients");
            modelBuilder.Entity<DoctorModel>().ToTable("Doctors");

            
            modelBuilder.Entity<PatientModel>()
                .HasOne(p => p.MedicalCard)
                .WithOne(c => c.Patient)
                .HasForeignKey<MedicalCardModel>(c => c.PatientId);
        }
    }
}