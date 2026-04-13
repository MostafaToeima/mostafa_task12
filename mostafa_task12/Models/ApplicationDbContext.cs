using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options) { }

    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Doctor>().HasData(
    new Doctor { Id = 1, Name = "Dr Adam Nasser", Specialization = "Heart Specialist", ImageUrl = "doctor1.jpg" },
    new Doctor { Id = 2, Name = "Dr Lina Mostafa", Specialization = "Skin Care", ImageUrl = "doctor2.jpg" },
    new Doctor { Id = 3, Name = "Dr Karim Fathy", Specialization = "Brain Surgeon", ImageUrl = "doctor3.jpg" },
    new Doctor { Id = 4, Name = "Dr Salma Reda", Specialization = "Children Care", ImageUrl = "doctor4.jpg" },
    new Doctor { Id = 5, Name = "Dr Omar Tarek", Specialization = "Dental Expert", ImageUrl = "doctor5.jpg" },
    new Doctor { Id = 6, Name = "Dr Mariam Ashraf", Specialization = "Mental Therapy", ImageUrl = "doctor6.jpg" },

 
    new Doctor { Id = 7, Name = "Dr Ahmed Samir", Specialization = "Orthopedics", ImageUrl = "doctor1.jpg" },
    new Doctor { Id = 8, Name = "Dr Nour Hassan", Specialization = "Neurology", ImageUrl = "doctor2.jpg" },
    new Doctor { Id = 9, Name = "Dr Hany Adel", Specialization = "Eye Specialist", ImageUrl = "doctor3.jpg" },
    new Doctor { Id = 10, Name = "Dr Mona Khaled", Specialization = "Gynecology", ImageUrl = "doctor4.jpg" },
    new Doctor { Id = 11, Name = "Dr Tarek Fathy", Specialization = "ENT Specialist", ImageUrl = "doctor5.jpg" },
    new Doctor { Id = 12, Name = "Dr Rania Youssef", Specialization = "Nutrition", ImageUrl = "doctor6.jpg" }


  );
    }
}