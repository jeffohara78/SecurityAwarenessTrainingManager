namespace SecurityAwarenessTrainingManager
{
    public class TrainingCourse
    { 
        public int CourseId { get; set; }

        public string CourseName { get; set; }

        public string Category { get; set; }

        public string RequiredFrequency { get; set; }

        public TrainingCourse()
        { 
        }

        public TrainingCourse(int courseId, string courseName, string category, string requiredFrequency)
        {
            CourseId = courseId;
            CourseName = courseName;
            Category = category;
            RequiredFrequency = requiredFrequency;
        }
    }
}