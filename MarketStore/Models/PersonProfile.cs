namespace SecureCart.Models
{
    public class PersonProfile
    {
        public string Image { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public User User { get; set; }
        public Login Login { get; set; }
    }
}
