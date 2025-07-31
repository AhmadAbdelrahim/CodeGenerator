using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CodeGenerator
{
    public partial class frmSelectDatabase : Form
    {
        public frmSelectDatabase()
        {
            InitializeComponent();
            dgvDadabases.DataSource = clsShow.GetDatabasessDetails();
        }
        public delegate void SendDatabaseHandler(object sender, string DatabaseName);
        public event SendDatabaseHandler SendDatabaseName;
        void SendData()
        {
            SendDatabaseName?.Invoke(this, dgvDadabases.CurrentRow.Cells[0].Value.ToString());
            this.Close();
        }
        private void dgvDadabases_DoubleClick(object sender, EventArgs e)
        {
            SendData();
        }

        private void selectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SendData();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SendData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
