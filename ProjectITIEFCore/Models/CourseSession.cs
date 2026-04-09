using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectITIEFCore.Models
{
    internal class CourseSession
    {
        public int Id { get; set; }
        public int CourseID { get; set; }
        public int InstructorID { get; set; }
        public DateTime Date { get; set; }
        public string? Title { get; set; }

        public Course? Course { get; set; }
        public Instructor? Instructor { get; set; }

        public ICollection<CourseSessionAttendance> Attendances { get; set; } = new List<CourseSessionAttendance>();



    }
}
