using Microsoft.EntityFrameworkCore;
using TaskMVC.Models;

namespace TaskMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\ProjectModels;Integrated Security=True;initial catalog=MvcTask;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr. Ahmed Ali", Specialization = "Cardiology", ImageUrl = "/images/doctor1.jpg" },
                new Doctor { Id = 2, Name = "Dr. Mona Hassan", Specialization = "Dermatology", ImageUrl = "/images/doctor2.jpg" },
                new Doctor { Id = 3, Name = "Dr. Karim Samir", Specialization = "Neurology", ImageUrl = "/images/doctor3.jpg" },
                new Doctor { Id = 4, Name = "Dr. Sarah Magdy", Specialization = "Pediatrics", ImageUrl = "/images/doctor4.jpg" },
                new Doctor { Id = 5, Name = "Dr. Omar Tarek", Specialization = "Orthopedics", ImageUrl = "/images/doctor5.jpg" },
                new Doctor { Id = 6, Name = "Dr. Laila Hany", Specialization = "Ophthalmology", ImageUrl = "/images/doctor6.jpg" },
                new Doctor { Id = 7, Name = "Dr. Youssef Nabil", Specialization = "ENT", ImageUrl = "/images/doctor1.jpg" },
                new Doctor { Id = 8, Name = "Dr. Huda Fathi", Specialization = "Psychiatry", ImageUrl = "/images/doctor2.jpg" },
                new Doctor { Id = 9, Name = "Dr. Khaled Mohamed", Specialization = "Urology", ImageUrl = "/images/doctor3.jpg" },
                new Doctor { Id = 10, Name = "Dr. Rana Adel", Specialization = "Dentistry", ImageUrl = "/images/doctor4.jpg" },
                new Doctor { Id = 11, Name = "Dr. Samir Lotfy", Specialization = "Gastroenterology", ImageUrl = "/images/doctor5.jpg" },
                new Doctor { Id = 12, Name = "Dr. Mariam Fouad", Specialization = "Gynecology", ImageUrl = "/images/doctor6.jpg" },
                new Doctor { Id = 13, Name = "Dr. Ibrahim Hassan", Specialization = "Oncology", ImageUrl = "/images/doctor1.jpg" },
                new Doctor { Id = 14, Name = "Dr. Farida Gamal", Specialization = "Rheumatology", ImageUrl = "/images/doctor2.jpg" },
                new Doctor { Id = 15, Name = "Dr. Mostafa Adel", Specialization = "Pulmonology", ImageUrl = "/images/doctor3.jpg" },
                new Doctor { Id = 16, Name = "Dr. Nourhan Essam", Specialization = "Family Medicine", ImageUrl = "/images/doctor4.jpg" },
                new Doctor { Id = 17, Name = "Dr. Walid Saad", Specialization = "General Surgery", ImageUrl = "/images/doctor5.jpg" },
                new Doctor { Id = 18, Name = "Dr. Dalia Hossam", Specialization = "Endocrinology", ImageUrl = "/images/doctor6.jpg" },
                new Doctor { Id = 19, Name = "Dr. Tamer Khalil", Specialization = "Plastic Surgery", ImageUrl = "/images/doctor1.jpg" },
                new Doctor { Id = 20, Name = "Dr. Salma Ehab", Specialization = "Radiology", ImageUrl = "/images/doctor2.jpg" }
            );
        }

    }
}

