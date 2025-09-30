namespace SunRiseAcademy
{
    public class Jwtsettings
    {
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int ExpiryMinute { get; set; }
    }
}
