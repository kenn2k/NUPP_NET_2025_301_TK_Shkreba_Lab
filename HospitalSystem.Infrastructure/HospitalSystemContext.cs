using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HospitalSystem.Infrastructure.Models;

namespace HospitalSystem.Infrastructure
{
    public class HospitalSystemContext : IdentityDbContext<HospitalUser>
    {
        public HospitalSystemContext(DbContextOptions<HospitalSystemContext> options) : base(options) { }

        public DbSet<PatientModel> Patients { get; set; }
        public DbSet<DoctorModel> Doctors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured) optionsBuilder.UseSqlite("Data Source=hospital.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MedicalEntityModel>().ToTable("MedicalEntities");
            modelBuilder.Entity<PatientModel>().ToTable("Patients");
            modelBuilder.Entity<DoctorModel>().ToTable("Doctors");
        }
    }
}