using SmartEduSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartEduSystem.Models
{
    internal class Instructor : Person, IReportable
    {
        public List<string> AssignedCourseCodes { get; set; } = new List<string>();
        private string _specialization = string.Empty;
        private decimal _baseSalary;
        public string Specialization
        {
            get { return _specialization; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Specialization cannot be null or empty.");
                }
                _specialization = value;
            }
        }

        public decimal BaseSalary
        {
            get { return _baseSalary; }

            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Base salary must be positive.");
                }
                _baseSalary = value;
            }
        }
        public decimal TotalSalary
        {
            get
            {
                return BaseSalary + (AssignedCourseCodes.Count * 150);
            }
        }

        public Instructor(int id, string fullname, string email, decimal baseSalary, string specialization) : base(id, fullname, email)
        {
            BaseSalary = baseSalary;
            Specialization = specialization;
        }

        public string GenerateSummaryReport()
        {
            return $"Instructor Report for {FullName}: Specialization in {Specialization}, Assigned to {AssignedCourseCodes.Count} courses , Base Salary: {BaseSalary:C}, Total Salary: {TotalSalary:C}";
        }

        public override string GetRoleDescription()
        {
            return "Instructor";
        }
        public override void DisplayProfile()
        {
            base.DisplayProfile();
            Console.WriteLine($"Specialization: {Specialization}");
            Console.WriteLine($"Base Salary: {BaseSalary:C}");
            Console.WriteLine($"Total Salary: {TotalSalary:C}");
        }
    }
}