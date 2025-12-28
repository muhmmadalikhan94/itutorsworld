namespace iTutorsWorld.API.DTOs
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? Level { get; set; }
        public string? Subject { get; set; }
        public string? FeeStatus { get; set; }
        public decimal? FeeDue { get; set; }
        public bool? IsApproved { get; set; }
        public string Token { get; set; }
    }
}