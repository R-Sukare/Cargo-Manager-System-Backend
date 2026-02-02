namespace CargoManager.Models
{
    public class AuthResponseModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }
    }
}
