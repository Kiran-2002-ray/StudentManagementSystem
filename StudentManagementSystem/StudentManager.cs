using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem
{
    public class StudentManager
    {
        private List<Student> students = new List<Student>();

        // Add new student
        public void AddStudent(Student student)
        {
            students.Add(student);
            Console.WriteLine("✅ Student added successfully!\n");
        }

        // View all students
        public void ViewStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("⚠️ No students found.\n");
                return;
            }

            Console.WriteLine("\n===== Student Records =====");
            foreach (var student in students)
            {
                student.DisplayInfo();
            }
            Console.WriteLine();
        }

        // Search by ID
        public void SearchStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
                student.DisplayInfo();
            else
                Console.WriteLine("⚠️ Student not found.");
        }

        // Update student
        public void UpdateStudent(int id, string newName, int newAge, string newCourse)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.Name = newName;
                student.Age = newAge;
                student.Course = newCourse;
                Console.WriteLine("✅ Student updated successfully!\n");
            }
            else
            {
                Console.WriteLine("⚠️ Student not found.\n");
            }
        }

        // Delete student
        public void DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine("✅ Student deleted successfully!\n");
            }
            else
            {
                Console.WriteLine("⚠️ Student not found.\n");
            }
        }
    }
}
