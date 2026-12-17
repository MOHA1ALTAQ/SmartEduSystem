using SmartEduSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartEduSystem.Models
{
    internal abstract class Course : IReportable, IDiscountable
    {
        public List<int> EnrolledStudentIds { get; set; } = new List<int>();
        private string _coursecode = string.Empty;
        private string _title = string.Empty;
        private decimal _basePrice;
        private Instructor _assignedInstructor = null!;

        public string CourseCode
        {
            get { return _coursecode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Course code cannot be null or empty.");
                }
                _coursecode = value;
            }
        }
        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Title cannot be null or empty.");
                }
                _title = value;
            }
        }
        public decimal BasePrice
        {
            get { return _basePrice; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Base price must be positive.");
                }
                _basePrice = value;
            }
        }

        public Instructor AssignedInstructor
        {
            get
            {
                return _assignedInstructor;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value), "Assigned instructor cannot be null.");
                }
                _assignedInstructor = value;
            }
        }
        protected Course(string courseCode, string title, decimal basePrice, Instructor assignedInstructor)
        {
            CourseCode = courseCode;
            Title = title;
            BasePrice = basePrice;
            AssignedInstructor = assignedInstructor;
        }

        public decimal ApplyDiscount(decimal discountPercentage)
        {
            if (discountPercentage < 0 || discountPercentage > 100)
            {
                throw new ArgumentException("Discount percentage must be between 0 and 100.");
            }
            decimal discountAmount = BasePrice * (discountPercentage / 100);
            return BasePrice - discountAmount;
        }

        public string GenerateSummaryReport()
        {
            return $"Course Report for {Title} ({CourseCode}): Base Price: {BasePrice:C}, Assigned Instructor: {AssignedInstructor.FullName}";
        }
    }
}
