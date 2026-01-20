using OrgApp.Core;

namespace OrgApp.Data
{
    public interface IOrganizationRepository
    {
        void EnsureSchema();
        bool ExistsByNameNoCase(string orgName);
        long Insert(Organization org);
    }
}
