using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectITIEFCore.Models
{
    internal class Instructor
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }

        public Department? Department { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();

    }
}
