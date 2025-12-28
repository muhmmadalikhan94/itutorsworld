namespace iTutorsWorld.API.Models;

public class Teacher : User
{
    public string CvPath { get; set; }
    public bool IsApproved { get; set; }
}
