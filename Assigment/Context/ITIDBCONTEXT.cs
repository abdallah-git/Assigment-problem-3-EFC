using Assigment.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Context
{
    internal class ITIDBCONTEXT : DbContext
    {

        public ITIDBCONTEXT() : base()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer($" Server=.;DataBase =Itiproblem ; Trusted_Connection=True;TrustServerCertificate=True ");
        }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasOne(b => b.Department)
                .WithMany(b => b.students)
                .IsRequired(true); 
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Department> departments { get; set; }


        public DbSet<Instructor> Instructors { get; set; }


        public DbSet<Course> Courses { get; set; }


        public DbSet<Topic> Topics { get; set; }




        public DbSet<Studcourse> sc { get; set; }


        public DbSet<CourseINS> iNs { get; set; }








    }
}



