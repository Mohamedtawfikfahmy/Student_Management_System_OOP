using System;
using System.Collections.Generic;

namespace StudentManagementSystem
{
    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();

        public bool Enroll(Course course)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                    return false;
            }
            Courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            string result = "Student ID: " + StudentId + ", Name: " + Name + ", Age: " + Age + ", Courses: ";
            if (Courses.Count == 0)
            {
                result += "None";
            }
            else
            {
                for (int i = 0; i < Courses.Count; i++)
                {
                    result += Courses[i].Title;
                    if (i < Courses.Count - 1)
                        result += ", ";
                }
            }
            return result;
        }
    }

    class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public string PrintDetails()
        {
            return "Instructor ID: " + InstructorId + ", Name: " + Name + ", Specialization: " + Specialization;
        }
    }

    class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public string PrintDetails()
        {
            string instrName = (Instructor != null) ? Instructor.Name : "None";
            return "Course ID: " + CourseId + ", Title: " + Title + ", Instructor: " + instrName;
        }
    }

    class StudentManager
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public List<Course> Courses { get; set; } = new List<Course>();
        public List<Instructor> Instructors { get; set; } = new List<Instructor>();

        public bool AddStudent(Student student)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == student.StudentId)
                    return false;
            }
            Students.Add(student);
            return true;
        }

        public bool AddCourse(Course course)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                    return false;
            }
            Courses.Add(course);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructor.InstructorId)
                    return false;
            }
            Instructors.Add(instructor);
            return true;
        }

        public Student FindStudent(int studentId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == studentId)
                    return Students[i];
            }
            return null;
        }

        public Student FindStudentByName(string name)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (string.Compare(Students[i].Name, name, true) == 0)
                    return Students[i];
            }
            return null;
        }

        public Course FindCourse(int courseId)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseId)
                    return Courses[i];
            }
            return null;
        }

        public Course FindCourseByTitle(string title)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (string.Compare(Courses[i].Title, title, true) == 0)
                    return Courses[i];
            }
            return null;
        }

        public Instructor FindInstructor(int instructorId)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructorId)
                    return Instructors[i];
            }
            return null;
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);
            if (student == null || course == null)
                return false;
            return student.Enroll(course);
        }

        public bool UpdateStudent(int studentId, string newName, int newAge)
        {
            Student student = FindStudent(studentId);
            if (student == null)
                return false;
            student.Name = newName;
            student.Age = newAge;
            return true;
        }

        public bool DeleteStudent(int studentId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == studentId)
                {
                    Students.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public bool IsStudentEnrolled(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            if (student == null) return false;
            for (int i = 0; i < student.Courses.Count; i++)
            {
                if (student.Courses[i].CourseId == courseId)
                    return true;
            }
            return false;
        }

        public string GetInstructorNameByCourseTitle(string title)
        {
            Course course = FindCourseByTitle(title);
            if (course == null || course.Instructor == null)
                return "Not found or no instructor assigned";
            return course.Instructor.Name;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();
            int choice = 0;

            do
            {
                
                Console.WriteLine("=== Student Management System ===");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by ID or Name");
                Console.WriteLine("9. Find Course by ID or Title");
                Console.WriteLine("10. Update Student Information");
                Console.WriteLine("11. Delete Student");
                Console.WriteLine("12. Check if Student Enrolled in Course ");
                Console.WriteLine("13. Get Instructor by Course Title ");
                Console.WriteLine("14. Exit");
                Console.Write("Enter your choice (1-14): ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Student ID: ");
                        int sid = int.Parse(Console.ReadLine());
                        Console.Write("Enter Name: ");
                        string sname = Console.ReadLine();
                        Console.Write("Enter Age: ");
                        int sage = int.Parse(Console.ReadLine());
                        Student newStudent = new Student { StudentId = sid, Name = sname, Age = sage };
                        if (manager.AddStudent(newStudent))
                            Console.WriteLine("Student added successfully.");
                        else
                            Console.WriteLine("Student ID already exists.");
                        break;

                    case 2:
                        Console.Write("Enter Instructor ID: ");
                        int iid = int.Parse(Console.ReadLine());
                        Console.Write("Enter Name: ");
                        string iname = Console.ReadLine();
                        Console.Write("Enter Specialization: ");
                        string spec = Console.ReadLine();
                        Instructor instr = new Instructor { InstructorId = iid, Name = iname, Specialization = spec };
                        if (manager.AddInstructor(instr))
                            Console.WriteLine("Instructor added.");
                        else
                            Console.WriteLine("Instructor ID already exists.");
                        break;

                    case 3:
                        Console.Write("Enter Course ID: ");
                        int cid = int.Parse(Console.ReadLine());
                        Console.Write("Enter Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter Instructor ID: ");
                        int instrId = int.Parse(Console.ReadLine());
                        Instructor instructor = manager.FindInstructor(instrId);
                        if (instructor == null)
                            Console.WriteLine("Instructor not found.");
                        else
                        {
                            Course course = new Course { CourseId = cid, Title = title, Instructor = instructor };
                            if (manager.AddCourse(course))
                                Console.WriteLine("Course added.");
                            else
                                Console.WriteLine("Course ID already exists.");
                        }
                        break;

                    case 4:
                        Console.Write("Enter Student ID: ");
                        int esid = int.Parse(Console.ReadLine());
                        Console.Write("Enter Course ID: ");
                        int ecid = int.Parse(Console.ReadLine());
                        if (manager.EnrollStudentInCourse(esid, ecid))
                            Console.WriteLine("Enrolled successfully.");
                        else
                            Console.WriteLine("Enrollment failed.");
                        break;

                    case 5:
                        Console.WriteLine("--- All Students ---");
                        if (manager.Students.Count == 0)
                            Console.WriteLine("No students.");
                        else
                            for (int i = 0; i < manager.Students.Count; i++)
                                Console.WriteLine(manager.Students[i].PrintDetails());
                        break;

                    case 6:
                        Console.WriteLine("--- All Courses ---");
                        if (manager.Courses.Count == 0)
                            Console.WriteLine("No courses.");
                        else
                            for (int i = 0; i < manager.Courses.Count; i++)
                                Console.WriteLine(manager.Courses[i].PrintDetails());
                        break;

                    case 7:
                        Console.WriteLine("--- All Instructors ---");
                        if (manager.Instructors.Count == 0)
                            Console.WriteLine("No instructors.");
                        else
                            for (int i = 0; i < manager.Instructors.Count; i++)
                                Console.WriteLine(manager.Instructors[i].PrintDetails());
                        break;

                    case 8:
                        Console.Write("Enter Student ID or Name: ");
                        string search = Console.ReadLine();
                        Student foundStudent = null;
                        int tempId;
                        if (int.TryParse(search, out tempId))
                            foundStudent = manager.FindStudent(tempId);
                        else
                            foundStudent = manager.FindStudentByName(search);
                        if (foundStudent != null)
                            Console.WriteLine(foundStudent.PrintDetails());
                        else
                            Console.WriteLine("Student not found.");
                        break;

                    case 9:
                        Console.Write("Enter Course ID or Title: ");
                        string csearch = Console.ReadLine();
                        Course foundCourse = null;
                        int tempCid;
                        if (int.TryParse(csearch, out tempCid))
                            foundCourse = manager.FindCourse(tempCid);
                        else
                            foundCourse = manager.FindCourseByTitle(csearch);
                        if (foundCourse != null)
                            Console.WriteLine(foundCourse.PrintDetails());
                        else
                            Console.WriteLine("Course not found.");
                        break;

                    case 10:
                        Console.Write("Enter Student ID to update: ");
                        int usid = int.Parse(Console.ReadLine());
                        Console.Write("New Name: ");
                        string uname = Console.ReadLine();
                        Console.Write("New Age: ");
                        int uage = int.Parse(Console.ReadLine());
                        if (manager.UpdateStudent(usid, uname, uage))
                            Console.WriteLine("Student updated.");
                        else
                            Console.WriteLine("Student not found.");
                        break;

                    case 11:
                        Console.Write("Enter Student ID to delete: ");
                        int dsid = int.Parse(Console.ReadLine());
                        if (manager.DeleteStudent(dsid))
                            Console.WriteLine("Student deleted.");
                        else
                            Console.WriteLine("Student not found.");
                        break;

                    case 12:
                        Console.Write("Enter Student ID: ");
                        int csid = int.Parse(Console.ReadLine());
                        Console.Write("Enter Course ID: ");
                        int ccid = int.Parse(Console.ReadLine());
                        if (manager.IsStudentEnrolled(csid, ccid))
                            Console.WriteLine("Yes, the student is enrolled.");
                        else
                            Console.WriteLine("No, the student is not enrolled.");
                        break;

                    case 13:
                        Console.Write("Enter Course Title: ");
                        string ctitle = Console.ReadLine();
                        Console.WriteLine("Instructor: " + manager.GetInstructorNameByCourseTitle(ctitle));
                        break;

                    case 14:
                        Console.WriteLine("Thank you for using the system. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please enter 1-14.");
                        break;
                }

               

            } while (choice > 14);
        }
    }
}