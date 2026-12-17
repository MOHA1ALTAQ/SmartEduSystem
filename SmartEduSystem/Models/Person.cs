using System;

namespace SmartEduSystem.Models
{
    public abstract class Person
    {
        private readonly int _id;
        private string _fullname = string.Empty;
        private string _email = string.Empty;

        public string FullName
        {
            get { return _fullname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be null or empty.");
                }

                _fullname = value.Trim();
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Email cannot be null or empty.");
                }

                if (!value.Contains("@"))
                {
                    throw new ArgumentException("Email must contain '@' symbol.");
                }

                _email = value.Trim();
            }
        }

        public int Id => _id;

        public abstract string GetRoleDescription();

        public virtual void DisplayProfile()
        {
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Full Name: {FullName}");
            Console.WriteLine($"Email: {Email}");
        }

        protected Person(int id, string fullname, string email)
        {
            if (id <= 0)
            {
                throw new ArgumentException("ID must be a positive integer.");
            }

            _id = id;
            FullName = fullname;
            Email = email;
        }
    }
}