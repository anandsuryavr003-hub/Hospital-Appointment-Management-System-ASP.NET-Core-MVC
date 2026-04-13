namespace Core_Project.Models
{
    public class Login
    {
        public int logid { get; set; }
        public int regid { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
        public string? logtype { get; set; }
        public string? message { get; set; }
    }
}
