namespace Coursework
{
    // Represents an administrative staff member.
    // Inherits from the Person base class.
    public class Administration : Person
    {
        // Stores the administrator's salary
        public decimal Salary { get; set; }

        // Indicates if the employee works full-time (true) or part-time (false)
        public bool IsFullTime { get; set; }

        // Stores exact working hours, utilizing a double to allow for partial hours (e.g., 7.5)
        public double WorkingHours { get; set; }

        // Constructor sets the default role to Administration
        public Administration()
        {
            // Automatically assign the role when the object is created
            Role = "Administration";
        }

        // Overrides the base method to include admin-specific operational data.
        public override string GetDetailInfo()
        {
            // Convert the boolean employment status into a human-readable string format
            string status = IsFullTime ? "Full-Time" : "Part-Time";

            // Return the complete formatted string for UI display
            return $"Name: {Name}\nRole: {Role}\nSalary: {Salary:C}\nStatus: {status}\nWorking Hours: {WorkingHours}";
        }
    }
}
