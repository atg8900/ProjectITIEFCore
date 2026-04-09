using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectITIEFCore.Models
{
    internal class Course
    {
        [Key]
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public int InstructorId { get; set; }
        public int? Duration { get; set; }
        public string? Name { get; set; }

        public Department? Department { get; set; }
        public Instructor? Instructor { get; set; }

        public ICollection<CourseStudent> CourseStudents { get; set; } = new List<CourseStudent>();
        public ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();

    }
}
