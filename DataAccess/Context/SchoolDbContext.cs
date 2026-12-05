using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Guardian> Guardians { get; set; }

        public DbSet<AcademicYear> AcademicYears { get; set; }

        public DbSet<Semester> Semesters { get; set; }

        public DbSet<Section> Sections { get; set; }

        public DbSet<Subject> Subjects { get; set; }

        public DbSet<ClassSubject> ClassSubjects { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Assessment> Assessments { get; set; }

        public DbSet<Grade> Grades { get; set; }

        public DbSet<Installment> Installments { get; set; }

        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchoolDbContext).Assembly);
        }
    }
}
