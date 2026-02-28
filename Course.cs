using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal class Course
    {
        private decimal _price;

        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public decimal Price
        {
            get => _price;
            set => _price = value >= 0 ? value : throw new ArgumentException("Price cannot be negative");
        }

        public Instructor Instructor { get; set; } = new Instructor();

        public void PublishCourse()
        {
            Console.WriteLine($"Course '{Title}' published by {Instructor.Name}");
        }

    }
}
