using Microsoft.EntityFrameworkCore;
using ProjectITIEFCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectITIEFCore.Context
{
    internal class AppContect:DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=ABDALLAH\MSSQLSERVER01;Database=EfcoreProject;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CourseSession> CourseSessions { get; set; }
        public DbSet<CourseStudent> CourseStudents { get; set; }
        public DbSet<CourseSessionAttendance> CourseSessionAttendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================================
            // Many-to-Many: CourseStudent
            // ================================
            modelBuilder.Entity<CourseStudent>()
                .HasKey(cs => new { cs.CourseID, cs.StudentID });

            modelBuilder.Entity<CourseStudent>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.CourseStudents)
                .HasForeignKey(cs => cs.CourseID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CourseStudent>()
                .HasOne(cs => cs.Student)
                .WithMany(s => s.CourseStudents)
                .HasForeignKey(cs => cs.StudentID)
                .OnDelete(DeleteBehavior.NoAction);

            // ================================
            // CourseSessionAttendance
            // ================================
            modelBuilder.Entity<CourseSessionAttendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CourseSessionAttendance>()
                .HasOne(a => a.CourseSession)
                .WithMany(cs => cs.Attendances)
                .HasForeignKey(a => a.CourseSessionId)
                .OnDelete(DeleteBehavior.NoAction);

            // ================================
            // Course → Instructor
            // ================================
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.NoAction);

            // ================================
            // Course → Department
            // ================================
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // ================================
            // CourseSession
            // ================================
            modelBuilder.Entity<CourseSession>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.CourseSessions)
                .HasForeignKey(cs => cs.CourseID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CourseSession>()
                .HasOne(cs => cs.Instructor)
                .WithMany(i => i.CourseSessions)
                .HasForeignKey(cs => cs.InstructorID)
                .OnDelete(DeleteBehavior.NoAction);

            // ================================
            // Department Manager (Self Reference)
            // ================================
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.NoAction);

            // ================================
            // Instructor → Department
            // ================================
            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
