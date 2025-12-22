namespace WebApplication1.Dtos
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }
    }
  

    // Models/LoginRequest.cs
    public class LoginRequest
    {
        public string userName { get; set; }
        public string password { get; set; }
    }

    // Models/LoginResponse.cs
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }    
    }
}
