namespace WebApplication1.Dtos
{
    public class ContactUsDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? NameFamily { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
        
    }
}
