using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectITIEFCore.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public ICollection<CourseStudent> CourseStudents { get; set; } = new List<CourseStudent>();
        public ICollection<CourseSessionAttendance> Attendances { get; set; } = new List<CourseSessionAttendance>();
    }
}
