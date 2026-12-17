using SmartEduSystem.Interfaces;
using SmartEduSystem.Models;
using System;
using System.Collections.Generic;

namespace SmartEduSystem.Manager
{
    internal class PlatformManager
    {
        public Dictionary<int, Student> Students { get; private set; } = new Dictionary<int, Student>();

        public Dictionary<int, Instructor> Instructors { get; private set; } = new Dictionary<int, Instructor>();

        public Dictionary<string, Course> Courses { get; private set; } = new Dictionary<string, Course>();

        public List<string> ActivityLogs { get; private set; } = new List<string>();

        public void AddUser(Person user)
        {
            if (user is Student student)
            {
                if (Students.ContainsKey(student.Id))
                    throw new InvalidOperationException($"Student with ID {student.Id} already exists.");

                Students.Add(student.Id, student);
            }
            else if (user is Instructor instructor)
            {
                if (Instructors.ContainsKey(instructor.Id))
                    throw new InvalidOperationException($"Instructor with ID {instructor.Id} already exists.");

                Instructors.Add(instructor.Id, instructor);
            }
            else
            {
                throw new InvalidOperationException("Unsupported user type.");
            }

            ActivityLogs.Add($"Added user: {user.FullName} (ID: {user.Id})");
        }

        public void CreateCourse(Course course)
        {
            if (!Instructors.ContainsKey(course.AssignedInstructor.Id))
            {
                throw new InvalidOperationException($"Assigned instructor with ID {course.AssignedInstructor.Id} does not exist.");
            }

            if (Courses.ContainsKey(course.CourseCode))
            {
                throw new InvalidOperationException($"Course with code {course.CourseCode} already exists.");
            }

            Courses.Add(course.CourseCode, course);

            Instructor instructor = Instructors[course.AssignedInstructor.Id];

            instructor.AssignedCourseCodes.Add(course.CourseCode);

            ActivityLogs.Add($"Created course: {course.Title} (Code: {course.CourseCode}) assigned to instructor: {instructor.FullName}");
        }

        public void EnrollStudent(int studentId, string courseCode)
        {
            if (!Students.ContainsKey(studentId))
            {
                throw new InvalidOperationException($"Student with ID {studentId} does not exist.");
            }

            if (!Courses.ContainsKey(courseCode))
            {
                throw new InvalidOperationException($"Course with code {courseCode} does not exist.");
            }

            Student student = Students[studentId];

            if (student.CourseGrades.ContainsKey(courseCode))
            {
                throw new InvalidOperationException("Student is already enrolled in this course.");
            }

            if (Courses[courseCode] is LiveCourse liveCourse)
            {
                if (liveCourse.EnrolledStudentIds.Count >= liveCourse.MaxSeats)
                {
                    throw new InvalidOperationException("Cannot enroll student: maximum seats reached for this live course.");
                }

                liveCourse.EnrolledStudentIds.Add(studentId);
            }

            student.CourseGrades.Add(courseCode, 0.0);

            ActivityLogs.Add($"Enrolled student: {student.FullName} (ID: {student.Id}) in course: {courseCode}");
        }

        public void UpdateGrade(int studentId, string courseCode, double grade)
        {
            if (!Students.ContainsKey(studentId))
            {
                throw new InvalidOperationException($"Student with ID {studentId} does not exist.");
            }

            if (!Courses.ContainsKey(courseCode))
            {
                throw new InvalidOperationException($"Course with code {courseCode} does not exist.");
            }

            Student student = Students[studentId];

            if (!student.CourseGrades.ContainsKey(courseCode))
            {
                throw new InvalidOperationException("Student is not enrolled in this course.");
            }

            if (grade < 0.0 || grade > 100.0)
            {
                throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 0 and 100.");
            }

            student.CourseGrades[courseCode] = grade;

            ActivityLogs.Add($"Updated grade for student: {student.FullName} (ID: {student.Id}) in course: {courseCode} to {grade}");
        }

        public void HonorRoll()
        {
            foreach (var student in Students.Values)
            {
                double total = 0;

                foreach (var grade in student.CourseGrades.Values)
                {
                    total += grade;
                }

                if (student.CourseGrades.Count > 0)
                {
                    double average = total / student.CourseGrades.Count;

                    if (average > 85)
                    {
                        Console.WriteLine($"Student {student.FullName} (ID: {student.Id}) has an average grade of {average:F2}");

                        ActivityLogs.Add($"Student {student.FullName} (ID: {student.Id}) has an average grade of {average:F2} and is on the honor roll.");
                    }
                }
            }
        }

        public void GenerateReport()
        {
            foreach (var student in Students.Values)
            {
                student.DisplayProfile();

                Console.WriteLine(student.GenerateSummaryReport());
            }

            foreach (var instructor in Instructors.Values)
            {
                instructor.DisplayProfile();

                Console.WriteLine(instructor.GenerateSummaryReport());
            }

            foreach (var course in Courses.Values)
            {
                Console.WriteLine($"Course: {course.Title} (Code: {course.CourseCode})");

                Console.WriteLine(course.GenerateSummaryReport());
            }

            HonorRoll();
        }

        public void ApplyDiscount(string courseCode, decimal discount)
        {
            if (!Courses.ContainsKey(courseCode))
            {
                throw new InvalidOperationException($"Course with code {courseCode} does not exist.");
            }

            Course course = Courses[courseCode];

            decimal originalPrice = course.BasePrice;

            decimal discountedPrice = course.ApplyDiscount(discount);

            Console.WriteLine($"Original Price: {originalPrice}, Discounted Price: {discountedPrice}");

            ActivityLogs.Add($"Applied discount of {discount}% to course: {course.Title} (Code: {course.CourseCode})");
        }
    }
}