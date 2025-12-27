namespace iTutorsWorld.API.Models
{
    public class Student
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FeeStatus { get; set; } = "Unpaid";
        public User User { get; set; }
    }
}
