using SmartEduSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartEduSystem.Models
{
    internal class Student : Person, IReportable
    {
        public Dictionary<string, double> CourseGrades { get; set; } = new Dictionary<string, double>();
        public Student(int id, string fullname, string email) : base(id, fullname, email)
        {

        }

        public string GenerateSummaryReport()
        {

            return $"Student Report for {FullName}: Enrolled in {CourseGrades.Count} courses.";
        }

        public override string GetRoleDescription()
        {
            return "Student";
        }
        public override void DisplayProfile()
        {
            base.DisplayProfile();
            Console.WriteLine($"Enrolled Courses: {CourseGrades.Count}");
        }

    }
}
