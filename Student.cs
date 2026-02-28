using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal class Student : User
    {
        public string GradeLevel { get; set; } = string.Empty;
        public List<Course> EnrolledCourses { get; set; } = new List<Course>();

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Grade Level: {GradeLevel}");
            Console.WriteLine($"Enrolled Courses Count: {EnrolledCourses.Count}");
        }
    }
}
