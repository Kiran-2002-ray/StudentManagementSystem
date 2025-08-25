using System;

namespace StudentManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                StudentManager manager = new StudentManager();
                bool running = true;

                while (running)
                {
                    Console.WriteLine("===== Student Management System =====");
                    Console.WriteLine("1. Add Student");
                    Console.WriteLine("2. View All Students");
                    Console.WriteLine("3. Search Student by ID");
                    Console.WriteLine("4. Update Student");
                    Console.WriteLine("5. Delete Student");
                    Console.WriteLine("6. Exit");
                    Console.Write("Choose an option: ");

                    switch (Console.ReadLine())
                    {
                        case "1":
                            Console.Write("Enter ID: ");
                            int id = int.Parse(Console.ReadLine());
                            Console.Write("Enter Name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter Age: ");
                            int age = int.Parse(Console.ReadLine());
                            Console.Write("Enter Course: ");
                            string course = Console.ReadLine();

                            Student newStudent = new Student { Id = id, Name = name, Age = age, Course = course };
                            manager.AddStudent(newStudent);
                            break;

                        case "2":
                            manager.ViewStudents();
                            break;

                        case "3":
                            Console.Write("Enter ID to search: ");
                            int searchId = int.Parse(Console.ReadLine());
                            manager.SearchStudentById(searchId);
                            break;

                        case "4":
                            Console.Write("Enter ID to update: ");
                            int updateId = int.Parse(Console.ReadLine());
                            Console.Write("Enter new Name: ");
                            string newName = Console.ReadLine();
                            Console.Write("Enter new Age: ");
                            int newAge = int.Parse(Console.ReadLine());
                            Console.Write("Enter new Course: ");
                            string newCourse = Console.ReadLine();
                            manager.UpdateStudent(updateId, newName, newAge, newCourse);
                            break;

                        case "5":
                            Console.Write("Enter ID to delete: ");
                            int deleteId = int.Parse(Console.ReadLine());
                            manager.DeleteStudent(deleteId);
                            break;

                        case "6":
                            running = false;
                            Console.WriteLine("👋 Exiting... Goodbye!");
                            break;

                        default:
                            Console.WriteLine("⚠️ Invalid option, try again.\n");
                            break;
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❗ An error occurred: {ex.Message}");
                return;
            }
            
        }
    }
}
