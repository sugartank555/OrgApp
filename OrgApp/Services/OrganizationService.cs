using OrgApp.Core;
using OrgApp.Data;

namespace OrgApp.Services
{
    public class OrganizationService
    {
        private readonly IOrganizationRepository _repo;
        public OrganizationService(IOrganizationRepository repo) => _repo = repo;

        public (bool ok, long? orgId, ValidationResult? errors, string? message) Save(
            string orgName, string? address, string? phone, string? email)
        {
            var vr = OrganizationValidator.Validate(orgName, phone, email);
            if (!vr.IsValid) return (false, null, vr, null);

            if (_repo.ExistsByNameNoCase(orgName))
                return (false, null, null, "Organization Name already exists");

            var org = new Organization
            {
                OrgName = orgName.Trim(),
                Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
                Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
                Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim()
            };

            var id = _repo.Insert(org);
            return (true, id, null, "Save successfully");
        }
    }
}
