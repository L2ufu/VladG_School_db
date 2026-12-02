using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VladG_School
{
    public partial class frmBlank : Form
    {
        public frmBlank()
        {
            InitializeComponent();
        }
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void frmBlank_Load_1(object sender, EventArgs e)
        {
            var _con = new SqlConnection(
        "TrustServerCertificate=True;" +
        "Integrated Security=True;" +
        "Persist Security Info=False;" +
        "Initial Catalog=VladGromovSchool;" +
        "Data Source=KLABSQLW19S1,49172");

            var _adapter = new SqlDataAdapter("Select * from Students", _con);
            var _dt = new DataTable();
            _con.Open();
            _adapter.Fill(_dt);
            dgvStudents.DataSource = _dt;
        }
    }
}
