namespace ECommerceHubTests.Data
{
    public class UserCredential
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsValid { get; set; }
    }
}