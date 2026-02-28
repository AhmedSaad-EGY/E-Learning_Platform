using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal class Enrollment
    {

        private int _progressPercentage;

        public int EnrollmentId { get; set; }
        public Student Student { get; set; } = new Student();
        public Course Course { get; set; } = new Course();

        public int ProgressPercentage
        {
            get => _progressPercentage;
            private set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Progress must be between 0 and 100");

                _progressPercentage = value;
            }
        }

        public void UpdateProgress(int progress)
        {
            if (progress < 0 || progress > 100)
                throw new ArgumentException("Progress must be between 0 and 100");
            else
            {
                ProgressPercentage = progress;
                Console.WriteLine($"Progress updated to {ProgressPercentage}%");
            }
        }

        public void GetCertificate()
        {
            if (ProgressPercentage == 100)
                Console.WriteLine($"Certificate issued to {Student.Name} for course {Course.Title}");
            else
                Console.WriteLine("Course not completed yet.");
        }
    }
}
