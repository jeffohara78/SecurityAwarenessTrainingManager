/* Jeff O'Hara
 * 6/9/2026
 * 
 * Helps organizations assign, track, and manage cybersecurity and compliance training for employees. 
 * It monitors training progress, due dates, completion status, and training notes while providing dashboard reporting and JSON data persistence for recordkeeping.
 */

using System;

namespace SecurityAwarenessTrainingManager
{
    class Program
    {
        static void Main(string[] args)
        {
            TrainingManager manager = new TrainingManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("   SECURITY AWARENESS TRAINING MANAGER");
                Console.WriteLine("==========================================");
                Console.WriteLine("Track employees, security training courses,");
                Console.WriteLine("training assignments, due dates, and completion.");
                Console.WriteLine();
                Console.WriteLine("1. Add employee");
                Console.WriteLine("2. View employees");
                Console.WriteLine("3. Add training course");
                Console.WriteLine("4. View training courses");
                Console.WriteLine("5. Assign training");
                Console.WriteLine("6. View all training records");
                Console.WriteLine("7. View overdue training");
                Console.WriteLine("8. Update training status");
                Console.WriteLine("9. Add training note");
                Console.WriteLine("10. View training notes");
                Console.WriteLine("11. View training dashboard");
                Console.WriteLine("12. Exit");
                Console.Write("\nChoose an option 1 through 12: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.AddEmployee();
                }
                else if (choice == "2")
                {
                    manager.ViewEmployees();
                }
                else if (choice == "3")
                {
                    manager.AddTrainingCourse();
                }
                else if (choice == "4")
                {
                    manager.ViewTrainingCourses();
                }
                else if (choice == "5")
                {
                    manager.AssignTraining();
                }
                else if (choice == "6")
                {
                    manager.ViewAllTrainingRecords();
                }
                else if (choice == "7")
                {
                    manager.ViewOverdueTraining();
                }
                else if (choice == "8")
                {
                    manager.UpdateTrainingStatus();
                }
                else if (choice == "9")
                {
                    manager.AddTrainingNote();
                }
                else if (choice == "10")
                {
                    manager.ViewTrainingNotes();
                }
                else if (choice == "11")
                {
                    manager.ViewTrainingDashboard();
                }
                else if (choice == "12")
                {
                    running = false;
                    Console.WriteLine("Exiting Security Awareness Training Manager.");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please choose 1 through 12.");
                }
            }
        }
    }
}