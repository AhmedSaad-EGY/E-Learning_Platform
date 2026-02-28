namespace E_Learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IPayment> list = new List<IPayment>()
            {
                new CreditCardPayment(),
                new PayPalPayment(),
            };

            Instructor instructor = new Instructor
            {
                Id = 1,
                Name = "Ahmed Saad",
                Email = "ahmed@gmail.com",
                Specialization = "Backend Development"
            };

            Student student = new Student
            {
                Id = 2,
                Name = "Ali Hassan",
                Email = "ali@student.com",
                GradeLevel = "Senior"
            };

            Course course = new Course()
            {
                CourseId = 1,
                Title = "Advanced C#",
                Description = "Deep dive into OOP and .NET",
                Price = 500,
                Instructor = instructor
            };

            instructor.CreatedCourses.Add(course);
            course.PublishCourse();


            Enrollment enrollment = new Enrollment
            {
                EnrollmentId = 1,
                Student = student,
                Course = course
            };

            enrollment.UpdateProgress(100);
            enrollment.GetCertificate();

            List<IPayment> payments = new List<IPayment>
            {
                new CreditCardPayment(),
                new PayPalPayment()
            };

            foreach (var payment in payments)
            {
                payment.ProcessPayment(course.Price);
            }

            Console.WriteLine("\n--- Display Info ---");
            instructor.DisplayInfo();
            Console.WriteLine();
            student.DisplayInfo();
            
            PlatformLogger logger = new PlatformLogger();
            logger.log("System execution completed successfully.");



        }
    }
}
