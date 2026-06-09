using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;


namespace SecurityAwarenessTrainingManager
{
    public class TrainingManager
    {
        private List<Employee> employees = new List<Employee>();
        private List<TrainingCourse> courses = new List<TrainingCourse>();
        private List<TrainingRecord> records = new List<TrainingRecord>();

        private int nextEmployeeId = 1001;
        private int nextCourseId = 2001;
        private int nextRecordId = 5001;

        private string employeeFilePath = "employees.json";
        private string courseFilePath = "trainingCourses.json";
        private string recordFilePath = "trainingRecords.json";

        public TrainingManager()
        {
            LoadDataFromFiles();
        }

        public void AddEmployee()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("             ADD EMPLOYEE");
            Console.WriteLine("======================================");
            Console.WriteLine("Use this screen to add an employee who may");
            Console.WriteLine("need cybersecurity or compliance training.");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("- New employee who needs onboarding training");
            Console.WriteLine("- Current employee who needs annual training");
            Console.WriteLine("- Manager who needs compliance training");
            Console.WriteLine("- Contractor who needs security awareness training");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            string fullName = GetTextOrCancel("Full name, such as Sarah Miller: ");

            if (fullName == "0")
            {
                Console.WriteLine("Add employee cancelled.");
                return;
            }

            string department = GetTextOrCancel("Department, such as IT, HR, Finance, or Operations: ");

            if (department == "0")
            {
                Console.WriteLine("Add employee cancelled.");
                return;
            }

            string email = GetTextOrCancel("Email address, such as sarah.miller@company.com: ");

            if (email == "0")
            {
                Console.WriteLine("Add employee cancelled.");
                return;
            }

            Employee employee = new Employee(nextEmployeeId, fullName, department, email);

            employees.Add(employee);

            SaveDataToFiles();

            Console.WriteLine("\nEmployee added successfully.");
            Console.WriteLine($"Employee ID: {nextEmployeeId}");
            Console.WriteLine($"Name: {fullName}");
            Console.WriteLine($"Department: {department}");

            nextEmployeeId++;
        }

        public void ViewEmployees()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("             EMPLOYEE LIST");
            Console.WriteLine("======================================");

            if (employees.Count == 0)
            {
                Console.WriteLine("No employees have been added yet.");
                return;
            }

            foreach (Employee employee in employees)
            {
                Console.WriteLine($"\nEmployee ID: {employee.EmployeeId}");
                Console.WriteLine($"Name: {employee.FullName}");
                Console.WriteLine($"Department: {employee.Department}");
                Console.WriteLine($"Email: {employee.Email}");
            }
        }

        public void AddTrainingCourse()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          ADD TRAINING COURSE");
            Console.WriteLine("======================================");
            Console.WriteLine("Use this screen to add a cybersecurity,");
            Console.WriteLine("privacy, compliance, or workplace training course.");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("- Security Awareness Training");
            Console.WriteLine("- Phishing Awareness Training");
            Console.WriteLine("- Password Security Training");
            Console.WriteLine("- Data Protection Training");
            Console.WriteLine("- Remote Work Security Training");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            string courseName = GetTextOrCancel("Course name, such as Security Awareness Training: ");

            if (courseName == "0")
            {
                Console.WriteLine("Add training course cancelled.");
                return;
            }

            string category = GetCourseCategoryFromUser();

            if (category == "Cancel")
            {
                Console.WriteLine("Add training course cancelled.");
                return;
            }

            string frequency = GetFrequencyFromUser();

            if (frequency == "Cancel")
            {
                Console.WriteLine("Add training course cancelled.");
                return;
            }

            TrainingCourse course = new TrainingCourse(
                nextCourseId,
                courseName,
                category,
                frequency
            );

            courses.Add(course);

            SaveDataToFiles();

            Console.WriteLine("\nTraining course added successfully.");
            Console.WriteLine($"Course ID: {nextCourseId}");
            Console.WriteLine($"Course Name: {courseName}");
            Console.WriteLine($"Category: {category}");
            Console.WriteLine($"Required Frequency: {frequency}");

            nextCourseId++;
        }

        public void ViewTrainingCourses()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          TRAINING COURSES");
            Console.WriteLine("======================================");

            if (courses.Count == 0)
            {
                Console.WriteLine("No training courses have been added yet.");
                return;
            }

            foreach (TrainingCourse course in courses)
            {
                Console.WriteLine($"\nCourse ID: {course.CourseId}");
                Console.WriteLine($"Course Name: {course.CourseName}");
                Console.WriteLine($"Category: {course.Category}");
                Console.WriteLine($"Required Frequency: {course.RequiredFrequency}");
            }
        }

        public void AssignTraining()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("           ASSIGN TRAINING");
            Console.WriteLine("======================================");
            Console.WriteLine("A training assignment connects an employee");
            Console.WriteLine("to a course they need to complete by a due date.");
            Console.WriteLine();
            Console.WriteLine("This helps the organization track who has");
            Console.WriteLine("completed required security or compliance training.");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            if (employees.Count == 0)
            {
                Console.WriteLine("You must add an employee before assigning training.");
                return;
            }

            if (courses.Count == 0)
            {
                Console.WriteLine("You must add a training course before assigning training.");
                return;
            }

            DisplayEmployeeSummary();

            int employeeId = GetIdOrCancel("\nEnter Employee ID for this training assignment, or 0 to exit: ");

            if (employeeId == 0)
            {
                Console.WriteLine("Training assignment cancelled.");
                return;
            }

            Employee selectedEmployee = employees.Find(employee => employee.EmployeeId == employeeId);

            if (selectedEmployee == null)
            {
                Console.WriteLine("No employee with that ID was found.");
                return;
            }

            DisplayCourseSummary();

            int courseId = GetIdOrCancel("\nEnter Course ID to assign, or 0 to exit: ");

            if (courseId == 0)
            {
                Console.WriteLine("Training assignment cancelled.");
                return;
            }

            TrainingCourse selectedCourse = courses.Find(course => course.CourseId == courseId);

            if (selectedCourse == null)
            {
                Console.WriteLine("No course with that ID was found.");
                return;
            }

            DateTime dueDate = GetDateOrCancel("Due date, such as 12/15/2026, or 0 to exit: ");

            if (dueDate == DateTime.MinValue)
            {
                Console.WriteLine("Training assignment cancelled");
                return;
            }

            TrainingRecord record = new TrainingRecord(nextRecordId, employeeId, courseId, dueDate);

            records.Add(record);

            SaveDataToFiles();

            Console.WriteLine("\nTraining assigned successfully.");
            Console.WriteLine($"Record ID: {nextRecordId}");
            Console.WriteLine($"Employee: {selectedEmployee.FullName}");
            Console.WriteLine($"Course: {selectedCourse.CourseName}");
            Console.WriteLine($"Due Date: {dueDate.ToShortDateString()}");
            Console.WriteLine("Status: Assigned");

            nextRecordId++;

        }

        public void ViewAllTrainingRecords()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("        ALL TRAINING RECORDS");
            Console.WriteLine("======================================");

            if (records.Count == 0)
            {
                Console.WriteLine("No training records have been created yet.");
                return;
            }

            foreach (TrainingRecord record in records)
            {
                DisplayTrainingRecord(record);
            }
        }

        public void ViewOverdueTraining()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          OVERDUE TRAINING");
            Console.WriteLine("======================================");

            bool found = false;

            foreach (TrainingRecord record in records)
            {
                if (record.Status != "Completed" && record.GetDaysUntilDue() < 0)
                {
                    DisplayTrainingRecord(record);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No overdue training records found.");
            }
        }

        public void UpdateTrainingStatus()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("        UPDATE TRAINING STATUS");
            Console.WriteLine("======================================");
            Console.WriteLine("Use this screen to update an employee's");
            Console.WriteLine("training progress after their status changes.");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            if (records.Count == 0)
            {
                Console.WriteLine("No training records are available.");
                return;
            }

            DisplayRecordSummary();

            int recordId = GetIdOrCancel("\nEnter Record ID to update, or 0 to cancel: ");

            if (recordId == 0)
            {
                Console.WriteLine("Status update cancelled.");
                return;
            }

            TrainingRecord record = records.Find(item => item.RecordId == recordId);

            if (record == null)
            {
                Console.WriteLine("No training record with that ID was found.");
                return;
            }

            string status = GetTrainingStatusFromUser();

            if (status == "Cancel")
            {
                Console.WriteLine("Status update cancelled.");
                return;
            }

            record.Status = status;

            if (status == "Completed")
            {
                record.DateCompleted = DateTime.Now;
            }
            else
            {
                record.DateCompleted = null;
            }

            SaveDataToFiles();

            Console.WriteLine($"Training record {record.RecordId} updated to {record.Status}.");
        }

        public void AddTrainingNote()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("            ADD TRAINING NOTE");
            Console.WriteLine("======================================");
            Console.WriteLine("Use notes to document employee questions,");
            Console.WriteLine("completion issues, extensions, manager comments,");
            Console.WriteLine("or follow-up actions.");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            if (records.Count == 0)
            {
                Console.WriteLine("No training records are available.");
                return;
            }

            DisplayRecordSummary();

            int recordId = GetIdOrCancel("\nEnter Record ID for this note, or 0 to cancel: ");

            if (recordId == 0)
            {
                Console.WriteLine("Add note cancelled.");
                return;
            }

            TrainingRecord record = records.Find(item => item.RecordId == recordId);

            if (record == null)
            {
                Console.WriteLine("No training record with that ID was found.");
                return;
            }

            if (record.Notes == null)
            {
                record.Notes = new List<TrainingNote>();
            }

            string noteText = GetTextOrCancel("Note text, or 0 to cancel: ");

            if (noteText == "0")
            {
                Console.WriteLine("Add note cancelled.");
                return;
            }

            record.AddNote(new TrainingNote(noteText));

            SaveDataToFiles();

            Console.WriteLine("Training note added successfully.");
        }

        public void ViewTrainingNotes()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("            TRAINING NOTES");
            Console.WriteLine("======================================");

            if (records.Count == 0)
            {
                Console.WriteLine("No training records are available.");
                return;
            }

            DisplayRecordSummary();

            int recordId = GetIdOrCancel("\nEnter Record ID to view notes, or 0 to cancel: ");

            if (recordId == 0)
            {
                Console.WriteLine("View notes cancelled.");
                return;
            }

            TrainingRecord record = records.Find(item => item.RecordId == recordId);

            if (record == null)
            {
                Console.WriteLine("No training record with that ID was found.");
                return;
            }

            if (record.Notes == null || record.Notes.Count == 0)
            {
                Console.WriteLine("No notes have been added for this training record.");
                return;
            }

            foreach (TrainingNote note in record.Notes)
            {
                Console.WriteLine($"\n[{note.DateAdded}]");
                Console.WriteLine(note.NoteText);
            }
        }

        public void ViewTrainingDashboard()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          TRAINING DASHBOARD");
            Console.WriteLine("======================================");

            int assigned = 0;
            int inProgress = 0;
            int completed = 0;
            int overdue = 0;

            foreach (TrainingRecord record in records)
            {
                if (record.Status == "Assigned") assigned++;
                else if (record.Status == "In Progress") inProgress++;
                else if (record.Status == "Completed") completed++;

                if (record.Status != "Completed" && record.GetDaysUntilDue() < 0)
                {
                    overdue++;
                }
            }

            decimal completionRate = records.Count > 0
                ? ((decimal)completed / records.Count) * 100
                : 0;

            Console.WriteLine($"Employees in System: {employees.Count}");
            Console.WriteLine($"Training Courses: {courses.Count}");
            Console.WriteLine($"Training Records: {records.Count}");
            Console.WriteLine();
            Console.WriteLine("--- Training Status Counts ---");
            Console.WriteLine($"Assigned: {assigned}");
            Console.WriteLine($"In Progress: {inProgress}");
            Console.WriteLine($"Completed: {completed}");
            Console.WriteLine($"Overdue: {overdue}");
            Console.WriteLine();
            Console.WriteLine($"Completion Rate: {completionRate:F1}%");
        }

        private string GetCourseCategoryFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose course category:");
                Console.WriteLine("1. Security Awareness");
                Console.WriteLine("2. Phishing Awareness");
                Console.WriteLine("3. Password Security");
                Console.WriteLine("4. Data Protection");
                Console.WriteLine("5. Remote Work Security");
                Console.WriteLine("0. Cancel and return to main menu");
                Console.Write("Choose option 0 through 5: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "Security Awareness";
                if (choice == "2") return "Phishing Awareness";
                if (choice == "3") return "Password Security";
                if (choice == "4") return "Data Protection";
                if (choice == "5") return "Remote Work Security";
                if (choice == "0") return "Cancel";

                Console.WriteLine("Invalid option. Please choose 0 through 5.");
            }
        }

        private string GetFrequencyFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose required frequency:");
                Console.WriteLine("1. One Time");
                Console.WriteLine("2. Monthly");
                Console.WriteLine("3. Quarterly");
                Console.WriteLine("4. Annually");
                Console.WriteLine("0. Cancel and return to main menu");
                Console.Write("Choose option 0 through 4: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "One Time";
                if (choice == "2") return "Monthly";
                if (choice == "3") return "Quarterly";
                if (choice == "4") return "Annually";
                if (choice == "0") return "Cancel";

                Console.WriteLine("Invalid option. Please choose 0 through 4.");
            }
        }

        private string GetTrainingStatusFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose training status:");
                Console.WriteLine("1. Assigned");
                Console.WriteLine("2. In Progress");
                Console.WriteLine("3. Completed");
                Console.WriteLine("0. Cancel and return to main menu");
                Console.Write("Choose option 0 through 3: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "Assigned";
                if (choice == "2") return "In Progress";
                if (choice == "3") return "Completed";
                if (choice == "0") return "Cancel";

                Console.WriteLine("Invalid option. Please choose 0 through 3.");
            }
        }

        private string GetTextOrCancel(string prompt)
        {
            Console.Write(prompt);

            return Console.ReadLine().Trim();
        }

        private int GetIdOrCancel(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine().Trim();

                bool isValidNumber = int.TryParse(input, out int id);

                if (isValidNumber)
                {
                    return id;
                }

                Console.WriteLine("Invalid input, enter a number, or 0 to exit.");
            }
        }

        private DateTime GetDateOrCancel(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine().Trim();

                if (input == "0")
                {
                    return DateTime.MinValue;
                }

                bool isValidDate = DateTime.TryParse(input, out DateTime date);

                if (isValidDate)
                {
                    return date;
                }

                Console.WriteLine("Invalid date. Enter a date like 12/15/2026, or 0 to exit.");
            }
        }

        private void DisplayEmployeeSummary()
        {
            Console.WriteLine("\n--- Current Employees ---");

            foreach (Employee employee in employees)
            {
                Console.WriteLine($"ID: {employee.EmployeeId} | {employee.FullName} | Department: {employee.Department}");
            }
        }

        private void DisplayCourseSummary()
        {
            Console.WriteLine("\n--- Current Training Courses ---");

            foreach (TrainingCourse course in courses)
            {
                Console.WriteLine($"ID: {course.CourseId} | {course.CourseName} | Frequency: {course.RequiredFrequency}");
            }
        }

        private void DisplayRecordSummary()
        {
            Console.WriteLine("\n--- Current Training Records ---");

            foreach (TrainingRecord record in records)
            {
                Console.WriteLine($"Record ID: {record.RecordId} | Employee ID: {record.EmployeeId} | Course ID: {record.CourseId} | Status: {record.Status}");
            }
        }

        private void DisplayTrainingRecord(TrainingRecord record)
        { 
            Employee employee = employees.Find(item => item.EmployeeId == record.EmployeeId);

            TrainingCourse course = courses.Find(item => item.CourseId == record.CourseId);

            string employeeName = employee == null ? "Unknown Employee" : employee.FullName;

            string courseName = course == null ? "Unknown Course" : course.CourseName;

            int noteCount = record.Notes == null ? 0 : record.Notes.Count();

            int daysUntilDue = record.GetDaysUntilDue();

            string dueMessage = daysUntilDue >= 0
                ? $"{daysUntilDue} day(s) until due"
                : $"{Math.Abs(daysUntilDue)} day(s) overdue";

            Console.WriteLine("\n------------------------------");
            Console.WriteLine($"Record ID: {record.RecordId}");
            Console.WriteLine($"Employee: {employeeName}");
            Console.WriteLine($"Course: {courseName}");
            Console.WriteLine($"Status: {record.Status}");
            Console.WriteLine($"Date Assigned: {record.DateAssigned}");
            Console.WriteLine($"Due Date: {record.DueDate.ToShortDateString()}");
            Console.WriteLine($"Due Status: {dueMessage}");
            Console.WriteLine($"Notes: {noteCount}");

            if (record.DateCompleted.HasValue)
            { 
                Console.WriteLine($"Date Completed: {record.DateCompleted.Value}");
            }
        }

        private void SaveDataToFiles()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string employeeJson = JsonSerializer.Serialize(employees, options);
            string courseJson = JsonSerializer.Serialize(courses, options);
            string recordJson = JsonSerializer.Serialize(records, options);

            File.WriteAllText(employeeFilePath, employeeJson);
            File.WriteAllText(courseFilePath, courseJson);
            File.WriteAllText(recordFilePath, recordJson);
        }

        private void LoadDataFromFiles()
        {
            if (File.Exists(employeeFilePath))
            { 
                string employeeJson = File.ReadAllText(employeeFilePath);

                if (!string.IsNullOrWhiteSpace(employeeJson))
                {
                    employees = JsonSerializer.Deserialize<List<Employee>>(employeeJson);

                    if (employees == null)
                    { 
                        employees = new List<Employee>();
                    }
                }

            }

            if (File.Exists(courseFilePath))
            { 
                string courseJson = File.ReadAllText(courseFilePath);

                if (!string.IsNullOrWhiteSpace(courseJson))
                {
                    courses = JsonSerializer.Deserialize<List<TrainingCourse>>(courseJson);

                    if (courses == null)
                    { 
                        courses = new List<TrainingCourse>();
                    }
                }
            }

            if (File.Exists(recordFilePath))
            { 
                string recordJson = File.ReadAllText(recordFilePath);

                if (!string.IsNullOrWhiteSpace(recordJson))
                {
                    records = JsonSerializer.Deserialize<List<TrainingRecord>>(recordJson);

                    if (records == null)
                    { 
                        records = new List<TrainingRecord>();
                    }
                }
            }

            foreach (Employee employee in employees)
            {
                if (employee.EmployeeId >= nextEmployeeId)
                {
                    nextEmployeeId = employee.EmployeeId + 1;
                }
            }

            foreach (TrainingCourse course in courses)
            {
                if (course.CourseId >= nextCourseId)
                { 
                    nextCourseId = course.CourseId + 1;
                }
            }

            foreach (TrainingRecord record in records)
            {
                if (record.RecordId >= nextRecordId)
                { 
                    nextRecordId = record.RecordId + 1;
                }

                if (record.Notes == null)
                {
                    record.Notes = new List<TrainingNote>();
                }
            }

        }
    }
}
