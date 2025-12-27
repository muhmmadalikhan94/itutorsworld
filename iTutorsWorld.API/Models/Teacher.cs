public class Teacher
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string CvPath { get; set; }
    public bool Approved { get; set; } = false;
    public User User { get; set; }
}
