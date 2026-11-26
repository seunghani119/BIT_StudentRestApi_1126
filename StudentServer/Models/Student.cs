namespace StudentServer.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public string Department { get; set; } = "";
        public int Age { get; set; }
        public string Phone { get; set; } = "";
        public int Score { get; set; }
    }
}