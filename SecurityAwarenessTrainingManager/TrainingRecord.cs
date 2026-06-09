using System;
using System.Collections.Generic;

namespace SecurityAwarenessTrainingManager
{
    public class TrainingRecord
    { 
        public int RecordId { get; set; }

        public int EmployeeId { get; set; }

        public int CourseId { get; set; }

        public string Status { get; set; }

        public DateTime DateAssigned { get; set; }

        public DateTime DueDate {  get; set; }

        public DateTime? DateCompleted { get; set; }

        public List<TrainingNote> Notes { get; set; }

        public TrainingRecord()
        { 
            Notes = new List<TrainingNote>();
        }

        public TrainingRecord(int recordId, int employeeId, int courseId, DateTime dueDate)
        { 
            RecordId = recordId;
            EmployeeId = employeeId;
            CourseId = courseId;
            Status = "Assigned";
            DateAssigned = DateTime.Now;
            DueDate = dueDate;
            DateCompleted = null;
            Notes = new List<TrainingNote>();
        }

        public int GetDaysUntilDue()
        { 
            return(DueDate.Date - DateTime.Today).Days;
        }

        public void AddNote(TrainingNote note)
        { 
            Notes.Add(note);
        }
    }
}