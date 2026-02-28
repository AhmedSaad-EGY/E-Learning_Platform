using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal class Instructor : User
    {
        public string? Specialization { get; set; }
        public List<Course> CreatedCourses { get; set; } = new List<Course>();

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Specialization: {Specialization}");
            Console.WriteLine($"Created Courses Count: {CreatedCourses.Count}");
        }
    }
}
