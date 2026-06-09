using System;

namespace SecurityAwarenessTrainingManager
{
    public class TrainingNote
    { 
        public string NoteText { get; set; }

        public DateTime DateAdded { get; set; }

        public TrainingNote()
        { 
        }

        public TrainingNote(string noteText)
        { 
            NoteText = noteText;
            DateAdded = DateTime.Now;
        }
    }
}