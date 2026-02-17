using Chipsoft.Assignments.EPDConsole.BL.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chipsoft.Assignments.EPDConsole.DAL
{
    public class EPDDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Physician> Physicians { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        // The following configures EF to create a Sqlite database file in the
        protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite($"Data Source=DAL/db/epd.db");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); 

            // Appointment -> Patient (many-to-one)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Appointment -> Physician (many-to-one)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Physician)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PhysicianId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
