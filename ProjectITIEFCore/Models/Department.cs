using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectITIEFCore.Models
{
    internal class Department
    {
        public int DepartmentId { get; set; }
        public int? ManagerId { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }

        public Instructor? Manager { get; set; }
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
