namespace Coursework
{
    // Represents a teaching staff member in the system.
    // Inherits from the Person base class to utilize polymorphic behavior.
    public class Teacher : Person
    {
        // Stores the teacher's financial compensation.
        // Uses the decimal data type to completely avoid floating-point rounding errors.
        public decimal Salary { get; set; }

        // Array initialized to a fixed size of 2 to satisfy the coursework constraints.
        // The UI layer must enforce this maximum before assigning values here.
        public string[] Subjects { get; set; } = new string[2];

        // Default constructor automatically assigns the role upon instantiation.
        public Teacher()
        {
            // Set the role immediately so filtering works correctly right away
            Role = "Teacher";
        }

        // Overrides the base method to include Teacher-specific data.
        public override string GetDetailInfo()
        {
            // Handle potential null values in the Subjects array gracefully.
            // If the array is null, default to "None" to prevent application crashes.
            string subjectsList = Subjects != null ? string.Join(", ", Subjects) : "None";

            // Return the fully formatted string combining base and specific properties.
            // Format the Salary property as local currency using the :C specifier.
            return $"Name: {Name}\nRole: {Role}\nSalary: {Salary:C}\nSubjects: {subjectsList}";
        }
    }
}
