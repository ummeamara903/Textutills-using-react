using Microsoft.EntityFrameworkCore;
using PaperMaker.models;
namespace PaperMaker.MyDb
{
    public class DataContext:DbContext
    { 
        public DataContext(DbContextOptions<DataContext> options):base(options) 
        {
        
        }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Question> Questions { get; set; }
        /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
       {
            // Use SQL Server, adjust the connection string as needed
            optionsBuilder.UseSqlServer("YourConnectionStringHere");
        }*/

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure the relationships and constraints
            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Organization)
                .WithMany(o => o.Branches)
                .HasForeignKey(b => b.OrganizationId);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.Branch)
                .WithMany(b => b.Departments)
                .HasForeignKey(d => d.BranchId);

            modelBuilder.Entity<Class>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Classes)
                .HasForeignKey(c => c.DepartmentId);

            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Class)
                .WithMany(c => c.Subjects)
                .HasForeignKey(s => s.ClassId);

            modelBuilder.Entity<Unit>()
                .HasOne(u => u.Subject)
                .WithMany(s => s.Units)
                .HasForeignKey(u => u.SubjectId);

            modelBuilder.Entity<Question>()
                .HasOne(q => q.Unit)
                .WithMany(u => u.Questions)
                .HasForeignKey(q => q.UnitId);
        }

    }
}
