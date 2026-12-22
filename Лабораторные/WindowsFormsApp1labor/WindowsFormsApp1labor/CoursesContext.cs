using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1labor
{
    public class CoursesContext : DbContext
    {
        public CoursesContext() : base("name=CoursesContext") { }

        
        public DbSet<People> People { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {


            // 1 — * 
            //modelBuilder.Entity<Course>()
            //    .HasRequired(c => c.Teacher)
            //    .WithMany(t => t.Courses)
            //    .HasForeignKey(c => c.TeacherId);

            //// * — * : 
            //modelBuilder.Entity<Course>()
            //    .HasMany(c => c.Students)//на курсе мн студ 
            //    .WithMany(s => s.Courses)
            //    .Map(m =>
            //    {
            //        m.ToTable("CourseStudents");
            //        m.MapLeftKey("CourseId");
            //        m.MapRightKey("StudentId");
            //    });
        }
    }
}
