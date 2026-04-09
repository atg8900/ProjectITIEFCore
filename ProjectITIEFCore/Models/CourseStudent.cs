using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectITIEFCore.Models
{
    internal class CourseStudent
    {
        public int CourseID { get; set; }
        public int StudentID { get; set; }

        public Course? Course { get; set; }
        public Student? Student { get; set; }
    }
}
