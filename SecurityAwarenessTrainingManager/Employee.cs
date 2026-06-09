namespace SecurityAwarenessTrainingManager
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; }

        public string Department { get; set; }

        public string Email { get; set; }

        public Employee()
        {
        }

        public Employee(int employeeId, string fullName, string department, string email)
        {
            EmployeeId = employeeId;
            FullName = fullName;
            Department = department;
            Email = email;
        }
    }
}