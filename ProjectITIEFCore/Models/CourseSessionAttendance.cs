using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectITIEFCore.Models
{
    internal class CourseSessionAttendance
    {
        public int Id { get; set; }
        public int CourseSessionId { get; set; }
        public int StudentId { get; set; }
        public int? Grade { get; set; }
        public string? Notes { get; set; }

        public CourseSession? CourseSession { get; set; }
        public Student? Student { get; set; }
    }
}
