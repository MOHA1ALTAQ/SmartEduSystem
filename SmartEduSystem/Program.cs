using SmartEduSystem.Manager;
using SmartEduSystem.Models;

namespace SmartEduSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlatformManager manager = new PlatformManager();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("Welcome to the Smart Education System!");
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. Create Course");
                Console.WriteLine("3. Enroll Student in Course");
                Console.WriteLine("4. Update Student Grade");
                Console.WriteLine("5. Apply Discount");
                Console.WriteLine("6. Generate Reports");
                Console.WriteLine("7. View Activity Logs");
                Console.WriteLine("8. Exit");
                Console.Write("Please select an option: ");

                string option = Console.ReadLine() ?? "";

                switch (option)
                {
                    case "1":
                        Console.WriteLine("Do You Want To Add :");
                        Console.WriteLine("1. Student");
                        Console.WriteLine("2. Instructor");

                        string user = Console.ReadLine() ?? "";

                        switch (user)
                        {
                            case "1":
                                {
                                    Console.WriteLine("Enter student id");
                                    bool isValid = int.TryParse(Console.ReadLine(), out int id);

                                    if (id > 0 && isValid)
                                    {
                                        Console.WriteLine("Correct id");

                                        string fullname = ReadRequiredText("Enter student full name");
                                        string email = ReadValidEmail();

                                        Person student = new Student(id, fullname, email);

                                        manager.AddUser(student);

                                        Console.WriteLine("Student added successfully!");
                                        Console.WriteLine($"Welcome : {fullname}, your email {email}, your id {id}.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid id please try again");
                                    }

                                    break;
                                }

                            case "2":
                                {
                                    Console.WriteLine("Enter Instructor id");
                                    bool isValid = int.TryParse(Console.ReadLine(), out int id);

                                    if (id > 0 && isValid)
                                    {
                                        Console.WriteLine("Correct id");

                                        string fullname = ReadRequiredText("Enter Instructor full name");
                                        string email = ReadValidEmail();

                                        Console.WriteLine("Enter The Salary");
                                        bool IsValidSalary = decimal.TryParse(Console.ReadLine(), out decimal salary);

                                        if (IsValidSalary && salary > 0)
                                        {
                                            Console.WriteLine($"Valid Salary {salary}");

                                            string specialization = ReadRequiredText("Enter the specialization");

                                            Person instructor = new Instructor(id, fullname, email, salary, specialization);

                                            manager.AddUser(instructor);

                                            Console.WriteLine("Instructor added successfully!");
                                            Console.WriteLine($"Welcome : {fullname}, your email {email}, your id {id}.");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Invalid salary");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid id please try again");
                                    }

                                    break;
                                }

                            default:
                                Console.WriteLine($"Invalid User Type {user}");
                                break;
                        }

                        break;

                    case "2":
                        Console.WriteLine("You have two types of Courses:");
                        Console.WriteLine("1. Live Course");
                        Console.WriteLine("2. Recorded Course");

                        string type = Console.ReadLine() ?? "";

                        string code = ReadRequiredText("Enter Course Code");
                        string title = ReadRequiredText("Enter Course Title");

                        Console.WriteLine("Enter Base Price");
                        bool isValidPrice = decimal.TryParse(Console.ReadLine(), out decimal price);

                        if (isValidPrice && price > 0)
                        {
                            Console.WriteLine("Enter Instructor Id");
                            bool instructorId = int.TryParse(Console.ReadLine(), out int id);

                            Instructor instructor = null!;

                            if (instructorId && manager.Instructors.ContainsKey(id))
                            {
                                instructor = manager.Instructors[id];
                                Console.WriteLine("Valid Instructor");
                            }
                            else
                            {
                                Console.WriteLine("Instructor not found");
                            }

                            if (instructor == null)
                            {
                                Console.WriteLine("Invalid Instructor. Cannot create course.");
                            }
                            else
                            {
                                Course course = null!;

                                if (type == "1")
                                {
                                    Console.WriteLine("Enter Maximum Seats");
                                    bool validSeats = int.TryParse(Console.ReadLine(), out int maxSeats);

                                    Console.WriteLine("Enter Live Hours");
                                    bool validHours = int.TryParse(Console.ReadLine(), out int liveHours);

                                    if (validSeats && maxSeats > 0 && validHours && liveHours > 0)
                                    {
                                        course = new LiveCourse(code, title, price, instructor, maxSeats, liveHours);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid Seats or Live Hours.");
                                    }
                                }
                                else if (type == "2")
                                {
                                    Console.WriteLine("Enter Total Videos Count");
                                    bool validVideos = int.TryParse(Console.ReadLine(), out int videos);

                                    Console.WriteLine("Does this course have Lifetime Access? (true/false)");
                                    bool validLifetime = bool.TryParse(Console.ReadLine(), out bool lifetime);

                                    if (validVideos && videos > 0 && validLifetime)
                                    {
                                        course = new RecordedCourse(code, title, price, instructor, videos, lifetime);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid Videos Count or Lifetime Access.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Course Type.");
                                }

                                if (course != null)
                                {
                                    manager.CreateCourse(course);
                                    Console.WriteLine("Course Created Successfully!");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Base Price.");
                        }

                        break;

                    case "3":
                        Console.WriteLine("Enter student id");
                        bool stuid = int.TryParse(Console.ReadLine(), out int uid);

                        if (stuid && manager.Students.ContainsKey(uid))
                        {
                            Console.WriteLine($"Student {uid} found");

                            Console.WriteLine("Enter Course Code");
                            string coursecode = Console.ReadLine() ?? "";

                            if (manager.Courses.ContainsKey(coursecode))
                            {
                                Console.WriteLine($"{coursecode} Found");

                                manager.EnrollStudent(uid, coursecode);

                                Console.WriteLine("Student enrolled successfully!");
                            }
                            else
                            {
                                Console.WriteLine($"{coursecode} not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Student ID or Student Not Found");
                        }

                        break;

                    case "4":
                        Console.WriteLine("Enter Student id");
                        bool IsValidID = int.TryParse(Console.ReadLine(), out int sid);

                        if (IsValidID && manager.Students.ContainsKey(sid))
                        {
                            Console.WriteLine($"{sid} found");

                            Console.WriteLine("Enter Course Code");
                            string coursecode = Console.ReadLine() ?? "";

                            if (manager.Courses.ContainsKey(coursecode))
                            {
                                Student student = manager.Students[sid];

                                Console.WriteLine($"{coursecode} Found");

                                if (student.CourseGrades.ContainsKey(coursecode))
                                {
                                    Console.WriteLine($"Student {sid} is Enrolled in {coursecode}");

                                    Console.WriteLine("Enter Student mark");
                                    bool stumark = double.TryParse(Console.ReadLine(), out double mark);

                                    if (stumark && mark >= 0 && mark <= 100)
                                    {
                                        manager.UpdateGrade(sid, coursecode, mark);

                                        Console.WriteLine($"Mark Updated To {mark}");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid Mark. Enter a number between 0 and 100.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine($"Student {sid} is not Enrolled in {coursecode}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"{coursecode} not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Student ID or Student Not Found");
                        }

                        break;

                    case "5":
                        Console.WriteLine("Enter Course Code");
                        string discountCode = Console.ReadLine() ?? "";

                        if (manager.Courses.ContainsKey(discountCode))
                        {
                            Console.WriteLine("Enter Discount Percentage");
                            bool validDiscount = decimal.TryParse(Console.ReadLine(), out decimal discount);

                            if (validDiscount && discount >= 0 && discount <= 100)
                            {
                                manager.ApplyDiscount(discountCode, discount);
                            }
                            else
                            {
                                Console.WriteLine("Invalid Discount Percentage");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Course Not Found");
                        }

                        break;

                    case "6":
                        manager.GenerateReport();
                        break;

                    case "7":
                        if (manager.ActivityLogs.Count > 0)
                        {
                            foreach (var log in manager.ActivityLogs)
                            {
                                Console.WriteLine(log);
                            }
                        }
                        else
                        {
                            Console.WriteLine("No Activity Logs Found");
                        }

                        break;

                    case "8":
                        exit = true;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine($"Invalid option {option}");
                        break;
                }

                Console.WriteLine();
            }
        }

        static string ReadRequiredText(string message)
        {
            string input;

            do
            {
                Console.WriteLine(message);
                input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                }

            } while (string.IsNullOrWhiteSpace(input));

            return input.Trim();
        }

        static string ReadValidEmail()
        {
            string email;

            do
            {
                Console.WriteLine("Enter Your email:");
                email = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                {
                    Console.WriteLine("Invalid email. Please try again.");
                }

            } while (string.IsNullOrWhiteSpace(email) || !email.Contains("@"));

            return email.Trim();
        }
    }
}