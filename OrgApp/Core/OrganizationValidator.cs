using System.Text.RegularExpressions;

namespace OrgApp.Core
{
    public static class OrganizationValidator
    {
        private static readonly Regex EmailRegex =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public static ValidationResult Validate(string orgName, string? phone, string? email)
        {
            var r = new ValidationResult();

            orgName = (orgName ?? "").Trim();
            phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
            email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();

            if (string.IsNullOrWhiteSpace(orgName))
                r.Add("OrgName", "Organization Name is required");
            else if (orgName.Length < 3 || orgName.Length > 255)
                r.Add("OrgName", "Organization Name length must be 3-255");

            if (email != null && !EmailRegex.IsMatch(email))
                r.Add("Email", "Email is invalid");

            if (phone != null)
            {
                if (!phone.All(char.IsDigit))
                    r.Add("Phone", "Phone must contain digits only");
                else if (phone.Length < 9 || phone.Length > 12)
                    r.Add("Phone", "Phone length must be 9-12");
            }

            return r;
        }
    }
}
