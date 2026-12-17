using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartEduSystem.Models
{
    internal class RecordedCourse : Course
    {
        private int _totalVideosCount;
        private bool _hasLifetimeAccess;
        public int TotalVideosCount
        {
            get
            {
                return _totalVideosCount;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Total video count must be positive.");
                }
                _totalVideosCount = value;
            }
        }
        public bool HasLifetimeAccess
        {
            get
            {
                return _hasLifetimeAccess;
            }
            set
            {
                _hasLifetimeAccess = value;
            }
        }
        public RecordedCourse(string courseCode, string title, decimal basePrice, Instructor assignedInstructor, int totalVideosCount, bool hasLifetimeAccess) : base(courseCode, title, basePrice, assignedInstructor)
        {
            TotalVideosCount = totalVideosCount;
            HasLifetimeAccess = hasLifetimeAccess;
        }
        public decimal CalculateFinalPrice()
        {
            decimal finalPrice = BasePrice;
            if (HasLifetimeAccess)
            {
                finalPrice += 20; 
            }
            return finalPrice;
        }
    }
}
