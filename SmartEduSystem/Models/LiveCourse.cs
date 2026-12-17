using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartEduSystem.Models
{
    internal class LiveCourse : Course
    {
        private int _maxSeats;
        private int _liveHours;
        public int MaxSeats
        {
            get
            {
                return _maxSeats;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Max seats must be positive.");
                }
                _maxSeats = value;
            }
        }
        public int LiveHours
        {
            get
            {
                return _liveHours;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Live hours must be positive.");
                }
                _liveHours = value;
            }
        }
        public LiveCourse(string courseCode, string title, decimal basePrice, Instructor assignedInstructor, int maxSeats, int liveHours) : base(courseCode, title, basePrice, assignedInstructor)
        {
            MaxSeats = maxSeats;
            LiveHours = liveHours;
        }

        public decimal CalculateFinalPrice()
        {

            return BasePrice + (BasePrice * 10 / 100);
        }
    }
}
