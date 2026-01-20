namespace OrgApp.Core
{
    public class Organization
    {
        public long OrgID { get; set; }
        public string OrgName { get; set; } = "";
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
