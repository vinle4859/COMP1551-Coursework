namespace Coursework
{
    // Represents an enrolled student in the system.
    // Inherits from the Person base class.
    public class Student : Person
    {
        // Array initialized to hold exactly 3 strings to satisfy the strict requirement.
        // The UI layer is responsible for enforcing this before setting the array.
        public string[] Subjects { get; set; } = new string[3];

        // Constructor sets the default role to Student
        public Student()
        {
            // Automatically assign the role when the object is created
            Role = "Student";
        }

        // Overrides the base method to include student-specific subjects.
        public override string GetDetailInfo()
        {
            // Handle potential null arrays to prevent runtime errors when joining strings
            string subjectsList = Subjects != null ? string.Join(", ", Subjects) : "None";

            // Return the combined base details and the student's enrolled subjects
            return $"Name: {Name}\nRole: {Role}\nEnrolled Subjects: {subjectsList}";
        }
    }
}
