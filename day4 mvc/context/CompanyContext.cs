using day4_mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace day4_mvc.context
{
    public class CompanyContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=DESKTOP-O86GMNI;Database=Day04mvc;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var departments = new List<Department>()
            {
                new Department {  DeptId = 1 , DeptName = "SD" },
                new Department {  DeptId = 2 , DeptName = "UI" },
                new Department {  DeptId = 3 , DeptName = "Mob" },
                new Department {  DeptId = 4 , DeptName = "Network" },
            };
            var students = new List<Student>()
            {
                new Student { Id = 1, Name = "Ahmed Ali", Age = 25, Salary = 5000.00m, Address = "Cairo", Email = "ahmed.ali@example.com", DepartmentId = 1 },
                new Student { Id = 2, Name = "Mona Said", Age = 30, Salary = 7000.00m, Address = "Giza", Email = "mona.said@example.com",  DepartmentId = 2 },
                new Student { Id = 3, Name = "Youssef Gamal", Age = 28, Salary = 6200.00m, Address = "Alexandria", Email = "youssef.g@example.com", DepartmentId = 3 },
                new Student { Id = 4, Name = "Sara Fathy", Age = 22, Salary = 4500.00m, Address = "Mansoura", Email = "sara.fathy@example.com", DepartmentId = 1 },
                new Student { Id = 5, Name = "Khaled Nour", Age = 35, Salary = 9500.00m, Address = "Tanta", Email = "khaled.n@example.com", DepartmentId = 2 },
                new Student { Id = 6, Name = "Nour Hassan", Age = 27, Salary = 7100.00m, Address = "Zagazig", Email = "nour.hassan@example.com", DepartmentId = 3 },
                new Student { Id = 7, Name = "Omar Adel", Age = 29, Salary = 8000.00m, Address = "Ismailia", Email = "omar.adel@example.com", DepartmentId = 1 },
                new Student { Id = 8, Name = "Laila Samir", Age = 32, Salary = 8800.00m, Address = "Aswan", Email = "laila.samir@example.com", DepartmentId = 2 },
                new Student { Id = 9, Name = "Hassan Omar", Age = 26, Salary = 5700.00m, Address = "Fayoum", Email = "hassan.omar@example.com", DepartmentId = 3 },
                new Student { Id = 10, Name = "Dina Nabil", Age = 24, Salary = 5200.00m, Address = "Luxor", Email = "dina.nabil@example.com", DepartmentId = 4 }
            };
            modelBuilder
                 .Entity<Department>()
                 .HasData(departments);

            modelBuilder
                 .Entity<Student>()
                 .HasData(students);

            base.OnModelCreating(modelBuilder);
        }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Department> Departments { get; set; }

    }
}

