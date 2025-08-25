using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CodeGenerator
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void TextBoxEmpty()
        {
            if (txtBusiness.Text == "" && txtDataAccess.Text == "")
            {
                btClearBusiness.Enabled = false;
                btClearDataAccess.Enabled = false;
            }
            else
            {
                btClearDataAccess.Enabled = true;
                btClearBusiness.Enabled = true;
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            //dgvTables.DataSource = null;
            //dgvColumns.DataSource = null;

            plGenerat2.Visible = false;
            TextBoxEmpty();
            groupBox3.Enabled = false;
            groupBox4.Enabled = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;

            if (clsShow.IsDataBaseExist(txtDatabase.Text))
            {
                plGenerat2.Visible = true;
                txtFilter.Enabled = true;
                btnNone.Enabled = true;
                clsShow.SetConnectionString(txtDatabase.Text);
                dgvTables.DataSource = clsShow.GetTablesDetails();
            }
            else
            {
                plGenerat2.Visible = false;

                dgvTables.DataSource = null;
                dgvColumns.DataSource = null;

                plGenerat2.Enabled = false;

                txtFilter.Enabled = false;

                btnNone.Enabled = false;

                ClearSelect();
                lblTableName.Text = "????";

                txtBusiness.Text = "";
                txtDataAccess.Text = "";

                MessageBox.Show("Database not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.Cursor = Cursors.Default;
        }
        private void btnSelect_Click(object sender, EventArgs e)
        {
            frmSelectDatabase frm = new frmSelectDatabase();
            frm.SendDatabaseName += Frm_SendDatabaseName;
            frm.ShowDialog();
        }
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            dgvTables.DataSource = clsShow.GetTablesDetailsByName(txtFilter.Text);
        }
        private void btnNone_Click(object sender, EventArgs e)
        {
            dgvTables.DataSource = clsShow.GetTablesDetails();
            txtFilter.Text = "";
        }
      
        private void ClearSelect()
        {
            cbTableBy_Column1.Items.Clear();
            cbExistBy_Column1.Items.Clear();
            cbExistBy_Column2.Items.Clear();
            dgvTableBy.Rows.Clear();
            dgvIsExistBy.Rows.Clear();
        }
        private void dgvTables_DoubleClick(object sender, EventArgs e)
        {
            SetTableClickSettings();
            groupBox3.Enabled = true;
            groupBox4.Enabled = true;
        }
        private void SetTableClickSettings()
        {
            if (dgvTables.Rows.Count == 0)
                return;

            this.Cursor = Cursors.WaitCursor;

            plGenerat2.Enabled = true;
            ClearSelect();

            string TableName = dgvTables.CurrentRow.Cells[0].Value.ToString();
            lblTableName.Text = $"({TableName})";
            dgvColumns.DataSource = clsShow.GetColumnsDetails(TableName);

            LoadColumnsTComboBoxs(dgvColumns.DataSource as DataTable);

            this.Cursor = Cursors.Default;
        }
        private void LoadColumnsTComboBoxs(DataTable dt)
        {
            foreach (DataRow Row in dt.Rows)
            {
                cbTableBy_Column1.Items.Add(Row["COLUMN_NAME"]);
                cbExistBy_Column1.Items.Add(Row["COLUMN_NAME"]);
                cbExistBy_Column2.Items.Add(Row["COLUMN_NAME"]);
            }
            cbTableBy_Column1.Items.Remove(cbTableBy_Column1.Items[0]);
            cbExistBy_Column1.Items.Remove(cbExistBy_Column1.Items[0]);
            cbExistBy_Column2.Items.Remove(cbExistBy_Column2.Items[0]);
        }
     
        void ResetIsExistsComboBoxs()
        {
            cbExistBy_Column1.SelectedIndex = -1;
            cbExistBy_Column2.SelectedIndex = -1;
        }
        private bool IsRowsExist(object Column1)
        {
            foreach (DataGridViewRow Row in dgvIsExistBy.Rows)
            {
                if(Row.Cells["IsExistBy_Column2"].Value == null && Row.Cells["IsExistBy_Column1"].Value == Column1) 
                    return true;
            }
            return false;
        }
        private bool IsRowsExist(object Column1, object Column2)
        {
            foreach (DataGridViewRow Row in dgvIsExistBy.Rows)
            {
                if (Row.Cells["IsExistBy_Column1"].Value == Column1 && Row.Cells["IsExistBy_Column2"].Value == Column2)
                    return true;
            }

            return false;
        }
        private void tsmiSelect_Click(object sender, EventArgs e)
        {
            SetTableClickSettings();
            groupBox3.Enabled = true;
            groupBox4.Enabled = true;
        }

        private void rbtnFirstTime_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnFirstTime.Checked)
            {
                btnCheckAll.Enabled = true;
                btnUncheckAll.Enabled = true;            

                foreach (CheckBox C in groupBox2.Controls)
                {
                    C.Checked = true;
                }
            }
        }
        private void rbtnAddNewMethods_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnAddNewMethods.Checked)
            {
                btnCheckAll.Enabled = false;
                btnUncheckAll.Enabled = false;
                
                foreach (CheckBox C in groupBox2.Controls)
                {
                    C.Checked = false;
                }
            }
        }

        private void CheckingRadioButtons()
        {
            string TableName = dgvTables.CurrentRow.Cells[0].Value.ToString();
            txtBusiness.Text = "";
            txtDataAccess.Text = "";
            string Code = "";

            gbGetTableBy.Enabled = false;


            if (rbtnFirstTime.Checked)
            {
                txtBusiness.Text += clsGetCode.GenerateBussinessInitializedCode(TableName);
            }

            if (chkFind.Checked)
            {
                txtDataAccess.Text += clsGetCode.FindCode(TableName);
                txtBusiness.Text += clsGetCode.GetBussinessFindCode(TableName);
            }

            if (chkEdit.Checked)
            {
                txtDataAccess.Text += clsGetCode.EditCode(TableName);
                txtBusiness.Text += clsGetCode.GetBussinessEditCode(TableName);
            }

            if (chkDelete.Checked)
            {
                Code = clsGetCode.DeleteCode(TableName);
                txtDataAccess.Text += Code;
                txtBusiness.Text += clsGetCode.GetAnotherBussinessFunctionCode(Code, TableName);
                Code = "";
            }

            if (chkGetTable.Checked)
            {
                Code = clsGetCode.GetTableCode(TableName);
                txtDataAccess.Text += Code;
                txtBusiness.Text += clsGetCode.GetAnotherBussinessFunctionCode(Code, TableName);
                Code = "";
            }

            if (chkGetTableByID.Checked)
            {             
                Code = clsGetCode.GetTableByColumnCode(TableName, (dgvColumns.DataSource as DataTable).Rows[0]["COLUMN_NAME"].ToString());
                txtDataAccess.Text += Code;
                txtBusiness.Text += clsGetCode.GetAnotherBussinessFunctionCode(Code, TableName);
                Code = "";
            }
            GenerateTableBy(TableName);

            if (chkIsExistByID.Checked)
            {
                Code = clsGetCode.IsExistByOneColumnCode(TableName, (dgvColumns.DataSource as DataTable).Rows[0]["COLUMN_NAME"].ToString());
                txtDataAccess.Text += Code;
                txtBusiness.Text += clsGetCode.GetAnotherBussinessFunctionCode(Code, TableName);
                Code = "";
            }
            GenerateIsExistBy(TableName);
        }
        private bool GenerateTableBy(string TableName)
        {
            string Code = "";
            foreach (DataGridViewRow Row in dgvTableBy.Rows)
            {
                Code = clsGetCode.GetTableByColumnCode(TableName, Row.Cells["Tableby_Column1"].Value.ToString());
                txtDataAccess.Text += Code;
                txtBusiness.Text += clsGetCode.GetAnotherBussinessFunctionCode(Code, TableName);

                Code = "";
            }

            return false;
        }
        private bool GenerateIsExistBy(string TableName)
        {
            string Code = "";
            foreach (DataGridViewRow Row in dgvIsExistBy.Rows)
            {
                if (Row.Cells["IsExistBy_Column2"].Value == null)
                {
                    Code = clsGetCode.IsExistByOneColumnCode(TableName, Row.Cells["IsExistBy_Column1"].Value.ToString());
                }
                else
                {
                    Code = clsGetCode.IsExistByTwoColumnCode(TableName, Row.Cells["IsExistBy_Column1"].Value.ToString(), Row.Cells["IsExistBy_Column2"].Value.ToString());
                }

                txtDataAccess.Text += Code;
                txtBusiness.Text += clsGetCode.GetAnotherBussinessFunctionCode(Code, TableName);
                Code = "";
            }

            return false;
        }
        private void btnCheckAll_Click(object sender, EventArgs e)
        {
            foreach (CheckBox C in groupBox2.Controls)
            {
                C.Checked = true;
            }
        }
        private void btnUncheckAll_Click(object sender, EventArgs e)
        {
            foreach (CheckBox C in groupBox2.Controls)
            {
                C.Checked = false;
            }
        }

        private void chkGetTableByID_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGetTableByID.Checked == true)
                gbGetTableBy.Enabled = true;
            else
                gbGetTableBy.Enabled = false;
        }
        private void chkIsExistByID_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsExistByID.Checked == true)
                gbIsExistBy.Enabled = true;
            else
                gbIsExistBy.Enabled = false;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            CheckingRadioButtons();

            TextBoxEmpty();           
        }

        private void _CopyText(TextBox textbox)
        {
            textbox.SelectAll();
            textbox.Copy();
        }
        private void btnCopyBusinessLayer_Click(object sender, EventArgs e)
        {
            _CopyText(txtBusiness);
        }
        private void btnCopyDataAccessLayer_Click(object sender, EventArgs e)
        {
            _CopyText(txtDataAccess);
        }

        private void tsmiDeleteTableBy_Click(object sender, EventArgs e)
        {
            if (dgvTableBy.SelectedCells.Count != 0)
            {
                cbTableBy_Column1.Items.Add(dgvTableBy.SelectedCells[0].Value);
                dgvTableBy.Rows.Remove(dgvTableBy.Rows[dgvTableBy.SelectedCells[0].RowIndex]);
            }
        }
        private void tsmiResetTableBy_Click(object sender, EventArgs e)
        {
            ReturnTotableBy();
            dgvTableBy.Rows.Clear();
        }
        private void ReturnTotableBy()
        {
            foreach (DataGridViewRow Row in dgvTableBy.Rows)
            {
                cbTableBy_Column1.Items.Add(Row.Cells["Tableby_Column1"].Value);
            }
        }
        private void tsmiDeleteIsExistBy_Click(object sender, EventArgs e)
        {
            if (dgvIsExistBy.SelectedCells.Count != 0)
            {
                dgvIsExistBy.Rows.Remove(dgvIsExistBy.Rows[dgvIsExistBy.SelectedCells[0].RowIndex]);
            }
        }
        private void tsmieResetIsExistBy_Click(object sender, EventArgs e)
        {
            dgvIsExistBy.Rows.Clear();
            erIsExitsby.SetError(cbExistBy_Column1, "");
            ResetIsExistsComboBoxs();
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            if (cbTableBy_Column1.SelectedIndex != -1)
            {
                dgvTableBy.Rows.Add(cbTableBy_Column1.SelectedItem);
                cbTableBy_Column1.Items.Remove(cbTableBy_Column1.SelectedItem);
            }
        }
        private void btnAddIsExist_Click(object sender, EventArgs e)
        {
            if (cbExistBy_Column1.SelectedIndex != -1 && cbExistBy_Column2.SelectedIndex != -1)
            {
                if (cbExistBy_Column1.SelectedItem == cbExistBy_Column2.SelectedItem)
                    erIsExitsby.SetError(cbExistBy_Column1, "**Column1 can't equal Column2.");

                else if (IsRowsExist(cbExistBy_Column1.SelectedItem, cbExistBy_Column2.SelectedItem))
                    erIsExitsby.SetError(cbExistBy_Column1, "This row is already exist.");

                else
                {
                    erIsExitsby.SetError(cbExistBy_Column1, "");
                    dgvIsExistBy.Rows.Add(cbExistBy_Column1.SelectedItem, cbExistBy_Column2.SelectedItem);
                    ResetIsExistsComboBoxs();
                }
            }
            else
            {
                object SelectedItem;

                if (cbExistBy_Column1.SelectedIndex != -1)
                    SelectedItem = cbExistBy_Column1.SelectedItem;

                else
                    SelectedItem = cbExistBy_Column2.SelectedItem;

                if (!IsRowsExist(SelectedItem))
                {
                    dgvIsExistBy.Rows.Add(SelectedItem);
                    erIsExitsby.SetError(cbExistBy_Column1, "");
                    ResetIsExistsComboBoxs();
                }
                else
                {
                    erIsExitsby.SetError(cbExistBy_Column1, "This row is already exist.");
                }
            }
        }

        private void Frm_SendDatabaseName(object sender, string DatabaseName)
        {
            txtDatabase.Text = DatabaseName;
            btnSearch.PerformClick();
        }

        private void btClearBusiness_Click(object sender, EventArgs e)
        {
            txtBusiness.Clear();
            btClearBusiness.Enabled = false;
        }

        private void btClearDataAccess_Click(object sender, EventArgs e)
        {
            txtDataAccess.Clear();
            btClearDataAccess.Enabled = false;           
        }

        private void btnResetAll_Click(object sender, EventArgs e)
        {
            txtDatabase.Text = "";
            dgvTables.DataSource = null;
            dgvColumns.DataSource = null;
            plGenerat2.Visible = false;
            txtBusiness.Text = "";
            txtDataAccess.Text = "";

        }
    }
}