namespace OrgApp
{
    public partial class FormDirectorManagement : Form
    {
        private readonly long _orgId;

        public FormDirectorManagement(long orgId)
        {
            InitializeComponent();
            _orgId = orgId;
        }

        private void FormDirectorManagement_Load(object sender, EventArgs e)
        {
            lblInfo.Text = $"Director Management - OrgID = {_orgId}";
        }
    }
}
