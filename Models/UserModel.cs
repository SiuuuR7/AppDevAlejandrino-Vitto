namespace MyMvcApp.Models
{
    // This class is just a container for data. It has no logic.
    public class UserModel
    {
        // The '= string.Empty' prevents the app from crashing if the user leaves a box blank.
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // New features
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;
    }
}