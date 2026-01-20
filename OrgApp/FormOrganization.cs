using OrgApp.Data;
using OrgApp.Services;

namespace OrgApp
{
    public partial class FormOrganization : Form
    {
        private readonly OrganizationService _service;
        private long? _currentOrgId;

        public FormOrganization()
        {
            InitializeComponent();

            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.db");
            var connStr = $"Data Source={dbPath}";

            var repo = new OrganizationRepository(connStr);
            repo.EnsureSchema();

            _service = new OrganizationService(repo);
        }

        private void FormOrganization_Load(object sender, EventArgs e)
        {
            btnDirector.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            var (ok, orgId, errors, message) = _service.Save(
                txtOrgName.Text,
                txtAddress.Text,
                txtPhone.Text,
                txtEmail.Text
            );

            if (errors != null)
            {
                foreach (var kv in errors.Errors)
                {
                    if (kv.Key == "OrgName") errorProvider1.SetError(txtOrgName, kv.Value);
                    if (kv.Key == "Phone") errorProvider1.SetError(txtPhone, kv.Value);
                    if (kv.Key == "Email") errorProvider1.SetError(txtEmail, kv.Value);
                }
                return;
            }

            if (!ok)
            {
                MessageBox.Show(message ?? "Save failed", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentOrgId = orgId;
            MessageBox.Show(message ?? "Save successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnDirector.Enabled = true;
        }

        private void btnDirector_Click(object sender, EventArgs e)
        {
            if (_currentOrgId == null) return;

            var f = new FormDirectorManagement(_currentOrgId.Value);
            f.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
