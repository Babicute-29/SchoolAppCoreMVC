namespace SchoolAppCoreMVC.Models
{
    public class Instructor
    {
        public int InstructorID { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime HireDate { get; set; }
    }
}