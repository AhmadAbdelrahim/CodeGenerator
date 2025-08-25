namespace CodeGenerator
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTables = new System.Windows.Forms.DataGridView();
            this.cmsTables = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.selectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvColumns = new System.Windows.Forms.DataGridView();
            this.lblTableName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDataAccess = new System.Windows.Forms.TextBox();
            this.txtBusiness = new System.Windows.Forms.TextBox();
            this.plGenerat2 = new System.Windows.Forms.Panel();
            this.gbIsExistBy = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbExistBy_Column1 = new System.Windows.Forms.ComboBox();
            this.dgvIsExistBy = new System.Windows.Forms.DataGridView();
            this.IsExistBy_Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsExistBy_Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsisExistBy = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDeleteIsExistBy = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmieResetIsExistBy = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddIsExist = new System.Windows.Forms.Button();
            this.cbExistBy_Column2 = new System.Windows.Forms.ComboBox();
            this.gbGetTableBy = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbTableBy_Column1 = new System.Windows.Forms.ComboBox();
            this.dgvTableBy = new System.Windows.Forms.DataGridView();
            this.Tableby_Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsTableBy = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiReset = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddTable = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkGetTableByID = new System.Windows.Forms.CheckBox();
            this.chkEdit = new System.Windows.Forms.CheckBox();
            this.chkIsExistByID = new System.Windows.Forms.CheckBox();
            this.chkFind = new System.Windows.Forms.CheckBox();
            this.chkDelete = new System.Windows.Forms.CheckBox();
            this.chkGetTable = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.rbtnAddNewMethods = new System.Windows.Forms.RadioButton();
            this.rbtnFirstTime = new System.Windows.Forms.RadioButton();
            this.btnUncheckAll = new System.Windows.Forms.Button();
            this.btnCheckAll = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.erIsExitsby = new System.Windows.Forms.ErrorProvider(this.components);
            this.label10 = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.btnNone = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnCopyBusinessLayer = new System.Windows.Forms.Button();
            this.btClearBusiness = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnCopyDataAccessLayer = new System.Windows.Forms.Button();
            this.btClearDataAccess = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnResetAll = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).BeginInit();
            this.cmsTables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumns)).BeginInit();
            this.plGenerat2.SuspendLayout();
            this.gbIsExistBy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsExistBy)).BeginInit();
            this.cmsisExistBy.SuspendLayout();
            this.gbGetTableBy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTableBy)).BeginInit();
            this.cmsTableBy.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erIsExitsby)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtDatabase
            // 
            this.txtDatabase.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDatabase.Location = new System.Drawing.Point(208, 82);
            this.txtDatabase.Margin = new System.Windows.Forms.Padding(4);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(195, 27);
            this.txtDatabase.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(14, 84);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enter Database Name";
            // 
            // dgvTables
            // 
            this.dgvTables.AllowUserToAddRows = false;
            this.dgvTables.AllowUserToDeleteRows = false;
            this.dgvTables.AllowUserToOrderColumns = true;
            this.dgvTables.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTables.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.DarkRed;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTables.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTables.ContextMenuStrip = this.cmsTables;
            this.dgvTables.Location = new System.Drawing.Point(12, 192);
            this.dgvTables.MultiSelect = false;
            this.dgvTables.Name = "dgvTables";
            this.dgvTables.ReadOnly = true;
            this.dgvTables.RowHeadersWidth = 26;
            this.dgvTables.RowTemplate.Height = 24;
            this.dgvTables.Size = new System.Drawing.Size(385, 414);
            this.dgvTables.TabIndex = 2;
            this.dgvTables.DoubleClick += new System.EventHandler(this.dgvTables_DoubleClick);
            // 
            // cmsTables
            // 
            this.cmsTables.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsTables.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsTables.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selectToolStripMenuItem});
            this.cmsTables.Name = "cmsTables";
            this.cmsTables.Size = new System.Drawing.Size(118, 30);
            // 
            // selectToolStripMenuItem
            // 
            this.selectToolStripMenuItem.Image = global::CodeGenerator.Properties.Resources.select32;
            this.selectToolStripMenuItem.Name = "selectToolStripMenuItem";
            this.selectToolStripMenuItem.Size = new System.Drawing.Size(117, 26);
            this.selectToolStripMenuItem.Text = "Select";
            this.selectToolStripMenuItem.Click += new System.EventHandler(this.tsmiSelect_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(14, 127);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tables";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DarkRed;
            this.label3.Location = new System.Drawing.Point(412, 161);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "Columns Of Table";
            // 
            // dgvColumns
            // 
            this.dgvColumns.AllowUserToAddRows = false;
            this.dgvColumns.AllowUserToDeleteRows = false;
            this.dgvColumns.AllowUserToOrderColumns = true;
            this.dgvColumns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvColumns.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DarkRed;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvColumns.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvColumns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvColumns.Location = new System.Drawing.Point(416, 192);
            this.dgvColumns.MultiSelect = false;
            this.dgvColumns.Name = "dgvColumns";
            this.dgvColumns.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvColumns.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvColumns.RowHeadersWidth = 26;
            this.dgvColumns.RowTemplate.Height = 24;
            this.dgvColumns.Size = new System.Drawing.Size(385, 414);
            this.dgvColumns.TabIndex = 4;
            // 
            // lblTableName
            // 
            this.lblTableName.AutoSize = true;
            this.lblTableName.Font = new System.Drawing.Font("Calibri", 12F);
            this.lblTableName.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTableName.Location = new System.Drawing.Point(539, 161);
            this.lblTableName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTableName.Name = "lblTableName";
            this.lblTableName.Size = new System.Drawing.Size(37, 19);
            this.lblTableName.TabIndex = 7;
            this.lblTableName.Text = "????";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 30F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkRed;
            this.label4.Location = new System.Drawing.Point(482, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(284, 49);
            this.label4.TabIndex = 8;
            this.label4.Text = "Code Generator";
            // 
            // txtDataAccess
            // 
            this.txtDataAccess.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.txtDataAccess.Location = new System.Drawing.Point(9, 52);
            this.txtDataAccess.Multiline = true;
            this.txtDataAccess.Name = "txtDataAccess";
            this.txtDataAccess.ReadOnly = true;
            this.txtDataAccess.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDataAccess.Size = new System.Drawing.Size(386, 284);
            this.txtDataAccess.TabIndex = 9;
            // 
            // txtBusiness
            // 
            this.txtBusiness.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtBusiness.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBusiness.Location = new System.Drawing.Point(6, 56);
            this.txtBusiness.Multiline = true;
            this.txtBusiness.Name = "txtBusiness";
            this.txtBusiness.ReadOnly = true;
            this.txtBusiness.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBusiness.Size = new System.Drawing.Size(391, 284);
            this.txtBusiness.TabIndex = 10;
            // 
            // plGenerat2
            // 
            this.plGenerat2.Controls.Add(this.gbIsExistBy);
            this.plGenerat2.Controls.Add(this.gbGetTableBy);
            this.plGenerat2.Controls.Add(this.groupBox2);
            this.plGenerat2.Controls.Add(this.groupBox1);
            this.plGenerat2.Controls.Add(this.btnUncheckAll);
            this.plGenerat2.Controls.Add(this.btnCheckAll);
            this.plGenerat2.Controls.Add(this.btnGenerate);
            this.plGenerat2.Enabled = false;
            this.plGenerat2.Location = new System.Drawing.Point(809, 84);
            this.plGenerat2.Name = "plGenerat2";
            this.plGenerat2.Size = new System.Drawing.Size(432, 850);
            this.plGenerat2.TabIndex = 31;
            // 
            // gbIsExistBy
            // 
            this.gbIsExistBy.Controls.Add(this.label9);
            this.gbIsExistBy.Controls.Add(this.label8);
            this.gbIsExistBy.Controls.Add(this.cbExistBy_Column1);
            this.gbIsExistBy.Controls.Add(this.dgvIsExistBy);
            this.gbIsExistBy.Controls.Add(this.btnAddIsExist);
            this.gbIsExistBy.Controls.Add(this.cbExistBy_Column2);
            this.gbIsExistBy.Font = new System.Drawing.Font("Calibri", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbIsExistBy.ForeColor = System.Drawing.Color.DarkRed;
            this.gbIsExistBy.Location = new System.Drawing.Point(6, 451);
            this.gbIsExistBy.Name = "gbIsExistBy";
            this.gbIsExistBy.Size = new System.Drawing.Size(420, 204);
            this.gbIsExistBy.TabIndex = 52;
            this.gbIsExistBy.TabStop = false;
            this.gbIsExistBy.Text = "Is Exist By:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkRed;
            this.label9.Location = new System.Drawing.Point(150, 31);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 15);
            this.label9.TabIndex = 50;
            this.label9.Text = "Column2";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkRed;
            this.label8.Location = new System.Drawing.Point(23, 31);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 15);
            this.label8.TabIndex = 49;
            this.label8.Text = "Column1";
            // 
            // cbExistBy_Column1
            // 
            this.cbExistBy_Column1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbExistBy_Column1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExistBy_Column1.Font = new System.Drawing.Font("Calibri", 12F);
            this.cbExistBy_Column1.FormattingEnabled = true;
            this.cbExistBy_Column1.Location = new System.Drawing.Point(23, 53);
            this.cbExistBy_Column1.Name = "cbExistBy_Column1";
            this.cbExistBy_Column1.Size = new System.Drawing.Size(120, 27);
            this.cbExistBy_Column1.TabIndex = 42;
            // 
            // dgvIsExistBy
            // 
            this.dgvIsExistBy.AllowUserToAddRows = false;
            this.dgvIsExistBy.AllowUserToDeleteRows = false;
            this.dgvIsExistBy.AllowUserToOrderColumns = true;
            this.dgvIsExistBy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvIsExistBy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvIsExistBy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIsExistBy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IsExistBy_Column1,
            this.IsExistBy_Column2});
            this.dgvIsExistBy.ContextMenuStrip = this.cmsisExistBy;
            this.dgvIsExistBy.Location = new System.Drawing.Point(23, 87);
            this.dgvIsExistBy.MultiSelect = false;
            this.dgvIsExistBy.Name = "dgvIsExistBy";
            this.dgvIsExistBy.ReadOnly = true;
            this.dgvIsExistBy.RowHeadersWidth = 4;
            this.dgvIsExistBy.RowTemplate.Height = 24;
            this.dgvIsExistBy.Size = new System.Drawing.Size(381, 108);
            this.dgvIsExistBy.TabIndex = 45;
            this.dgvIsExistBy.Tag = "IsExistBy";
            // 
            // IsExistBy_Column1
            // 
            this.IsExistBy_Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.IsExistBy_Column1.HeaderText = "Column1";
            this.IsExistBy_Column1.MinimumWidth = 6;
            this.IsExistBy_Column1.Name = "IsExistBy_Column1";
            this.IsExistBy_Column1.ReadOnly = true;
            this.IsExistBy_Column1.Width = 170;
            // 
            // IsExistBy_Column2
            // 
            this.IsExistBy_Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.IsExistBy_Column2.HeaderText = "Column2";
            this.IsExistBy_Column2.MinimumWidth = 6;
            this.IsExistBy_Column2.Name = "IsExistBy_Column2";
            this.IsExistBy_Column2.ReadOnly = true;
            this.IsExistBy_Column2.Width = 170;
            // 
            // cmsisExistBy
            // 
            this.cmsisExistBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsisExistBy.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsisExistBy.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDeleteIsExistBy,
            this.tsmieResetIsExistBy});
            this.cmsisExistBy.Name = "cmsTables";
            this.cmsisExistBy.Size = new System.Drawing.Size(122, 56);
            // 
            // tsmiDeleteIsExistBy
            // 
            this.tsmiDeleteIsExistBy.Image = global::CodeGenerator.Properties.Resources.clear32;
            this.tsmiDeleteIsExistBy.Name = "tsmiDeleteIsExistBy";
            this.tsmiDeleteIsExistBy.Size = new System.Drawing.Size(121, 26);
            this.tsmiDeleteIsExistBy.Text = "Delete";
            this.tsmiDeleteIsExistBy.Click += new System.EventHandler(this.tsmiDeleteIsExistBy_Click);
            // 
            // tsmieResetIsExistBy
            // 
            this.tsmieResetIsExistBy.Image = global::CodeGenerator.Properties.Resources.reset32;
            this.tsmieResetIsExistBy.Name = "tsmieResetIsExistBy";
            this.tsmieResetIsExistBy.Size = new System.Drawing.Size(121, 26);
            this.tsmieResetIsExistBy.Text = "Reset";
            this.tsmieResetIsExistBy.Click += new System.EventHandler(this.tsmieResetIsExistBy_Click);
            // 
            // btnAddIsExist
            // 
            this.btnAddIsExist.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAddIsExist.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddIsExist.FlatAppearance.BorderSize = 2;
            this.btnAddIsExist.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnAddIsExist.ForeColor = System.Drawing.Color.Red;
            this.btnAddIsExist.Image = global::CodeGenerator.Properties.Resources.add32;
            this.btnAddIsExist.Location = new System.Drawing.Point(275, 47);
            this.btnAddIsExist.Name = "btnAddIsExist";
            this.btnAddIsExist.Size = new System.Drawing.Size(41, 39);
            this.btnAddIsExist.TabIndex = 47;
            this.toolTip1.SetToolTip(this.btnAddIsExist, "+Add");
            this.btnAddIsExist.UseVisualStyleBackColor = true;
            this.btnAddIsExist.Click += new System.EventHandler(this.btnAddIsExist_Click);
            // 
            // cbExistBy_Column2
            // 
            this.cbExistBy_Column2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbExistBy_Column2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExistBy_Column2.Font = new System.Drawing.Font("Calibri", 12F);
            this.cbExistBy_Column2.FormattingEnabled = true;
            this.cbExistBy_Column2.Location = new System.Drawing.Point(150, 53);
            this.cbExistBy_Column2.Name = "cbExistBy_Column2";
            this.cbExistBy_Column2.Size = new System.Drawing.Size(114, 27);
            this.cbExistBy_Column2.TabIndex = 48;
            // 
            // gbGetTableBy
            // 
            this.gbGetTableBy.Controls.Add(this.label7);
            this.gbGetTableBy.Controls.Add(this.cbTableBy_Column1);
            this.gbGetTableBy.Controls.Add(this.dgvTableBy);
            this.gbGetTableBy.Controls.Add(this.btnAddTable);
            this.gbGetTableBy.Font = new System.Drawing.Font("Calibri", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbGetTableBy.ForeColor = System.Drawing.Color.DarkRed;
            this.gbGetTableBy.Location = new System.Drawing.Point(6, 214);
            this.gbGetTableBy.Name = "gbGetTableBy";
            this.gbGetTableBy.Size = new System.Drawing.Size(420, 220);
            this.gbGetTableBy.TabIndex = 52;
            this.gbGetTableBy.TabStop = false;
            this.gbGetTableBy.Text = "Get Table By:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkRed;
            this.label7.Location = new System.Drawing.Point(23, 30);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 15);
            this.label7.TabIndex = 47;
            this.label7.Text = "Column1";
            // 
            // cbTableBy_Column1
            // 
            this.cbTableBy_Column1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbTableBy_Column1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTableBy_Column1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTableBy_Column1.FormattingEnabled = true;
            this.cbTableBy_Column1.Location = new System.Drawing.Point(23, 52);
            this.cbTableBy_Column1.Name = "cbTableBy_Column1";
            this.cbTableBy_Column1.Size = new System.Drawing.Size(238, 26);
            this.cbTableBy_Column1.TabIndex = 40;
            // 
            // dgvTableBy
            // 
            this.dgvTableBy.AllowUserToAddRows = false;
            this.dgvTableBy.AllowUserToDeleteRows = false;
            this.dgvTableBy.AllowUserToOrderColumns = true;
            this.dgvTableBy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTableBy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvTableBy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTableBy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Tableby_Column1});
            this.dgvTableBy.ContextMenuStrip = this.cmsTableBy;
            this.dgvTableBy.Location = new System.Drawing.Point(23, 86);
            this.dgvTableBy.MultiSelect = false;
            this.dgvTableBy.Name = "dgvTableBy";
            this.dgvTableBy.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTableBy.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvTableBy.RowHeadersWidth = 4;
            this.dgvTableBy.RowTemplate.Height = 24;
            this.dgvTableBy.Size = new System.Drawing.Size(380, 127);
            this.dgvTableBy.TabIndex = 44;
            this.dgvTableBy.Tag = "TableBy";
            // 
            // Tableby_Column1
            // 
            this.Tableby_Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Tableby_Column1.HeaderText = "Column1";
            this.Tableby_Column1.MinimumWidth = 6;
            this.Tableby_Column1.Name = "Tableby_Column1";
            this.Tableby_Column1.ReadOnly = true;
            this.Tableby_Column1.Width = 170;
            // 
            // cmsTableBy
            // 
            this.cmsTableBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsTableBy.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsTableBy.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDelete,
            this.tsmiReset});
            this.cmsTableBy.Name = "cmsTables";
            this.cmsTableBy.Size = new System.Drawing.Size(122, 56);
            // 
            // tsmiDelete
            // 
            this.tsmiDelete.Image = global::CodeGenerator.Properties.Resources.clear32;
            this.tsmiDelete.Name = "tsmiDelete";
            this.tsmiDelete.Size = new System.Drawing.Size(121, 26);
            this.tsmiDelete.Text = "Delete";
            this.tsmiDelete.Click += new System.EventHandler(this.tsmiDeleteTableBy_Click);
            // 
            // tsmiReset
            // 
            this.tsmiReset.Image = global::CodeGenerator.Properties.Resources.reset32;
            this.tsmiReset.Name = "tsmiReset";
            this.tsmiReset.Size = new System.Drawing.Size(121, 26);
            this.tsmiReset.Text = "Reset";
            this.tsmiReset.Click += new System.EventHandler(this.tsmiResetTableBy_Click);
            // 
            // btnAddTable
            // 
            this.btnAddTable.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAddTable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddTable.FlatAppearance.BorderSize = 2;
            this.btnAddTable.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnAddTable.ForeColor = System.Drawing.Color.Red;
            this.btnAddTable.Image = global::CodeGenerator.Properties.Resources.add32;
            this.btnAddTable.Location = new System.Drawing.Point(275, 46);
            this.btnAddTable.Name = "btnAddTable";
            this.btnAddTable.Size = new System.Drawing.Size(41, 39);
            this.btnAddTable.TabIndex = 46;
            this.toolTip1.SetToolTip(this.btnAddTable, "+Add");
            this.btnAddTable.UseVisualStyleBackColor = true;
            this.btnAddTable.Click += new System.EventHandler(this.btnAddTable_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkGetTableByID);
            this.groupBox2.Controls.Add(this.chkEdit);
            this.groupBox2.Controls.Add(this.chkIsExistByID);
            this.groupBox2.Controls.Add(this.chkFind);
            this.groupBox2.Controls.Add(this.chkDelete);
            this.groupBox2.Controls.Add(this.chkGetTable);
            this.groupBox2.Location = new System.Drawing.Point(6, 101);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(286, 107);
            this.groupBox2.TabIndex = 53;
            this.groupBox2.TabStop = false;
            // 
            // chkGetTableByID
            // 
            this.chkGetTableByID.AutoSize = true;
            this.chkGetTableByID.Checked = true;
            this.chkGetTableByID.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGetTableByID.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkGetTableByID.Font = new System.Drawing.Font("Calibri", 10F);
            this.chkGetTableByID.Location = new System.Drawing.Point(9, 77);
            this.chkGetTableByID.Name = "chkGetTableByID";
            this.chkGetTableByID.Size = new System.Drawing.Size(105, 21);
            this.chkGetTableByID.TabIndex = 42;
            this.chkGetTableByID.Text = "GetTableByID";
            this.chkGetTableByID.UseVisualStyleBackColor = true;
            this.chkGetTableByID.CheckedChanged += new System.EventHandler(this.chkGetTableByID_CheckedChanged);
            // 
            // chkEdit
            // 
            this.chkEdit.AutoSize = true;
            this.chkEdit.Checked = true;
            this.chkEdit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkEdit.Font = new System.Drawing.Font("Calibri", 10F);
            this.chkEdit.Location = new System.Drawing.Point(9, 23);
            this.chkEdit.Name = "chkEdit";
            this.chkEdit.Size = new System.Drawing.Size(160, 21);
            this.chkEdit.TabIndex = 37;
            this.chkEdit.Text = "Edit (Update, Add New)";
            this.chkEdit.UseVisualStyleBackColor = true;
            // 
            // chkIsExistByID
            // 
            this.chkIsExistByID.AutoSize = true;
            this.chkIsExistByID.Checked = true;
            this.chkIsExistByID.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsExistByID.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkIsExistByID.Font = new System.Drawing.Font("Calibri", 10F);
            this.chkIsExistByID.Location = new System.Drawing.Point(187, 77);
            this.chkIsExistByID.Name = "chkIsExistByID";
            this.chkIsExistByID.Size = new System.Drawing.Size(89, 21);
            this.chkIsExistByID.TabIndex = 41;
            this.chkIsExistByID.Text = "IsExistByID";
            this.chkIsExistByID.UseVisualStyleBackColor = true;
            this.chkIsExistByID.CheckedChanged += new System.EventHandler(this.chkIsExistByID_CheckedChanged);
            // 
            // chkFind
            // 
            this.chkFind.AutoSize = true;
            this.chkFind.Checked = true;
            this.chkFind.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkFind.Font = new System.Drawing.Font("Calibri", 10F);
            this.chkFind.Location = new System.Drawing.Point(187, 23);
            this.chkFind.Name = "chkFind";
            this.chkFind.Size = new System.Drawing.Size(50, 21);
            this.chkFind.TabIndex = 38;
            this.chkFind.Text = "Find";
            this.chkFind.UseVisualStyleBackColor = true;
            // 
            // chkDelete
            // 
            this.chkDelete.AutoSize = true;
            this.chkDelete.Checked = true;
            this.chkDelete.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDelete.Font = new System.Drawing.Font("Calibri", 10F);
            this.chkDelete.Location = new System.Drawing.Point(9, 50);
            this.chkDelete.Name = "chkDelete";
            this.chkDelete.Size = new System.Drawing.Size(65, 21);
            this.chkDelete.TabIndex = 40;
            this.chkDelete.Text = "Delete";
            this.chkDelete.UseVisualStyleBackColor = true;
            // 
            // chkGetTable
            // 
            this.chkGetTable.AutoSize = true;
            this.chkGetTable.Checked = true;
            this.chkGetTable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGetTable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkGetTable.Font = new System.Drawing.Font("Calibri", 10F);
            this.chkGetTable.Location = new System.Drawing.Point(187, 50);
            this.chkGetTable.Name = "chkGetTable";
            this.chkGetTable.Size = new System.Drawing.Size(78, 21);
            this.chkGetTable.TabIndex = 39;
            this.chkGetTable.Text = "GetTable";
            this.chkGetTable.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.rbtnAddNewMethods);
            this.groupBox1.Controls.Add(this.rbtnFirstTime);
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 13F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkRed;
            this.groupBox1.Location = new System.Drawing.Point(6, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(286, 92);
            this.groupBox1.TabIndex = 52;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Generate Type";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(126, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 14);
            this.label5.TabIndex = 19;
            this.label5.Text = "(Fields / Constructor)";
            // 
            // rbtnAddNewMethods
            // 
            this.rbtnAddNewMethods.AutoSize = true;
            this.rbtnAddNewMethods.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbtnAddNewMethods.Font = new System.Drawing.Font("Calibri", 13F);
            this.rbtnAddNewMethods.ForeColor = System.Drawing.Color.DarkRed;
            this.rbtnAddNewMethods.Location = new System.Drawing.Point(32, 54);
            this.rbtnAddNewMethods.Name = "rbtnAddNewMethods";
            this.rbtnAddNewMethods.Size = new System.Drawing.Size(163, 26);
            this.rbtnAddNewMethods.TabIndex = 18;
            this.rbtnAddNewMethods.Text = "Add New Methods";
            this.rbtnAddNewMethods.UseVisualStyleBackColor = true;
            this.rbtnAddNewMethods.CheckedChanged += new System.EventHandler(this.rbtnAddNewMethods_CheckedChanged);
            // 
            // rbtnFirstTime
            // 
            this.rbtnFirstTime.AutoSize = true;
            this.rbtnFirstTime.Checked = true;
            this.rbtnFirstTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbtnFirstTime.Font = new System.Drawing.Font("Calibri", 13F);
            this.rbtnFirstTime.ForeColor = System.Drawing.Color.DarkRed;
            this.rbtnFirstTime.Location = new System.Drawing.Point(32, 26);
            this.rbtnFirstTime.Name = "rbtnFirstTime";
            this.rbtnFirstTime.Size = new System.Drawing.Size(99, 26);
            this.rbtnFirstTime.TabIndex = 17;
            this.rbtnFirstTime.TabStop = true;
            this.rbtnFirstTime.Text = "First Time";
            this.rbtnFirstTime.UseVisualStyleBackColor = true;
            this.rbtnFirstTime.CheckedChanged += new System.EventHandler(this.rbtnFirstTime_CheckedChanged);
            // 
            // btnUncheckAll
            // 
            this.btnUncheckAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUncheckAll.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnUncheckAll.ForeColor = System.Drawing.Color.Red;
            this.btnUncheckAll.Image = global::CodeGenerator.Properties.Resources.unchecked32;
            this.btnUncheckAll.Location = new System.Drawing.Point(300, 168);
            this.btnUncheckAll.Name = "btnUncheckAll";
            this.btnUncheckAll.Size = new System.Drawing.Size(41, 39);
            this.btnUncheckAll.TabIndex = 50;
            this.toolTip1.SetToolTip(this.btnUncheckAll, "Uncheck All");
            this.btnUncheckAll.UseVisualStyleBackColor = false;
            this.btnUncheckAll.Click += new System.EventHandler(this.btnUncheckAll_Click);
            // 
            // btnCheckAll
            // 
            this.btnCheckAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckAll.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheckAll.ForeColor = System.Drawing.Color.Red;
            this.btnCheckAll.Image = global::CodeGenerator.Properties.Resources.check32;
            this.btnCheckAll.Location = new System.Drawing.Point(300, 109);
            this.btnCheckAll.Name = "btnCheckAll";
            this.btnCheckAll.Size = new System.Drawing.Size(41, 39);
            this.btnCheckAll.TabIndex = 49;
            this.toolTip1.SetToolTip(this.btnCheckAll, "Check All");
            this.btnCheckAll.UseVisualStyleBackColor = false;
            this.btnCheckAll.Click += new System.EventHandler(this.btnCheckAll_Click);
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.GreenYellow;
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatAppearance.BorderSize = 2;
            this.btnGenerate.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.DarkRed;
            this.btnGenerate.Image = global::CodeGenerator.Properties.Resources.Generate_2_48;
            this.btnGenerate.Location = new System.Drawing.Point(191, 673);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(50, 61);
            this.btnGenerate.TabIndex = 37;
            this.toolTip1.SetToolTip(this.btnGenerate, "Generate");
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // erIsExitsby
            // 
            this.erIsExitsby.ContainerControl = this;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DarkRed;
            this.label10.Location = new System.Drawing.Point(14, 161);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(149, 19);
            this.label10.TabIndex = 32;
            this.label10.Text = "Filter By Table Name";
            // 
            // txtFilter
            // 
            this.txtFilter.Enabled = false;
            this.txtFilter.Font = new System.Drawing.Font("Calibri", 12F);
            this.txtFilter.Location = new System.Drawing.Point(170, 157);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(148, 27);
            this.txtFilter.TabIndex = 33;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            // 
            // btnNone
            // 
            this.btnNone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNone.Enabled = false;
            this.btnNone.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnNone.ForeColor = System.Drawing.Color.Red;
            this.btnNone.Location = new System.Drawing.Point(324, 156);
            this.btnNone.Name = "btnNone";
            this.btnNone.Size = new System.Drawing.Size(67, 29);
            this.btnNone.TabIndex = 50;
            this.btnNone.Text = "None";
            this.btnNone.UseVisualStyleBackColor = false;
            this.btnNone.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtBusiness);
            this.groupBox3.Controls.Add(this.btnCopyBusinessLayer);
            this.groupBox3.Controls.Add(this.btClearBusiness);
            this.groupBox3.Font = new System.Drawing.Font("Calibri", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.groupBox3.ForeColor = System.Drawing.Color.MediumBlue;
            this.groupBox3.Location = new System.Drawing.Point(12, 612);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(391, 322);
            this.groupBox3.TabIndex = 56;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Business Layer:";
            // 
            // btnCopyBusinessLayer
            // 
            this.btnCopyBusinessLayer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyBusinessLayer.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnCopyBusinessLayer.ForeColor = System.Drawing.Color.Red;
            this.btnCopyBusinessLayer.Image = global::CodeGenerator.Properties.Resources.copy32;
            this.btnCopyBusinessLayer.Location = new System.Drawing.Point(330, 9);
            this.btnCopyBusinessLayer.Name = "btnCopyBusinessLayer";
            this.btnCopyBusinessLayer.Size = new System.Drawing.Size(41, 39);
            this.btnCopyBusinessLayer.TabIndex = 52;
            this.toolTip1.SetToolTip(this.btnCopyBusinessLayer, "Copy");
            this.btnCopyBusinessLayer.UseVisualStyleBackColor = false;
            this.btnCopyBusinessLayer.Click += new System.EventHandler(this.btnCopyBusinessLayer_Click);
            // 
            // btClearBusiness
            // 
            this.btClearBusiness.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btClearBusiness.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btClearBusiness.ForeColor = System.Drawing.Color.Red;
            this.btClearBusiness.Image = global::CodeGenerator.Properties.Resources.clear32;
            this.btClearBusiness.Location = new System.Drawing.Point(253, 9);
            this.btClearBusiness.Name = "btClearBusiness";
            this.btClearBusiness.Size = new System.Drawing.Size(41, 39);
            this.btClearBusiness.TabIndex = 54;
            this.toolTip1.SetToolTip(this.btClearBusiness, "Clear");
            this.btClearBusiness.UseVisualStyleBackColor = false;
            this.btClearBusiness.Click += new System.EventHandler(this.btClearBusiness_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtDataAccess);
            this.groupBox4.Controls.Add(this.btnCopyDataAccessLayer);
            this.groupBox4.Controls.Add(this.btClearDataAccess);
            this.groupBox4.Font = new System.Drawing.Font("Calibri", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.groupBox4.ForeColor = System.Drawing.Color.MediumBlue;
            this.groupBox4.Location = new System.Drawing.Point(415, 612);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(388, 322);
            this.groupBox4.TabIndex = 57;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Data Access Layer:";
            // 
            // btnCopyDataAccessLayer
            // 
            this.btnCopyDataAccessLayer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyDataAccessLayer.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnCopyDataAccessLayer.ForeColor = System.Drawing.Color.Red;
            this.btnCopyDataAccessLayer.Image = global::CodeGenerator.Properties.Resources.copy32;
            this.btnCopyDataAccessLayer.Location = new System.Drawing.Point(330, 9);
            this.btnCopyDataAccessLayer.Name = "btnCopyDataAccessLayer";
            this.btnCopyDataAccessLayer.Size = new System.Drawing.Size(41, 39);
            this.btnCopyDataAccessLayer.TabIndex = 53;
            this.toolTip1.SetToolTip(this.btnCopyDataAccessLayer, "Copy");
            this.btnCopyDataAccessLayer.UseVisualStyleBackColor = false;
            this.btnCopyDataAccessLayer.Click += new System.EventHandler(this.btnCopyDataAccessLayer_Click);
            // 
            // btClearDataAccess
            // 
            this.btClearDataAccess.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btClearDataAccess.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btClearDataAccess.ForeColor = System.Drawing.Color.Red;
            this.btClearDataAccess.Image = global::CodeGenerator.Properties.Resources.clear32;
            this.btClearDataAccess.Location = new System.Drawing.Point(253, 9);
            this.btClearDataAccess.Name = "btClearDataAccess";
            this.btClearDataAccess.Size = new System.Drawing.Size(41, 39);
            this.btClearDataAccess.TabIndex = 55;
            this.toolTip1.SetToolTip(this.btClearDataAccess, "Clear");
            this.btClearDataAccess.UseVisualStyleBackColor = false;
            this.btClearDataAccess.Click += new System.EventHandler(this.btClearDataAccess_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.Red;
            this.btnSearch.Image = global::CodeGenerator.Properties.Resources.Search32;
            this.btnSearch.Location = new System.Drawing.Point(419, 76);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(41, 39);
            this.btnSearch.TabIndex = 6;
            this.toolTip1.SetToolTip(this.btnSearch, "Search");
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnResetAll
            // 
            this.btnResetAll.BackColor = System.Drawing.SystemColors.Control;
            this.btnResetAll.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnResetAll.ForeColor = System.Drawing.Color.Red;
            this.btnResetAll.Image = global::CodeGenerator.Properties.Resources.reset32;
            this.btnResetAll.Location = new System.Drawing.Point(757, 76);
            this.btnResetAll.Name = "btnResetAll";
            this.btnResetAll.Size = new System.Drawing.Size(41, 39);
            this.btnResetAll.TabIndex = 58;
            this.toolTip1.SetToolTip(this.btnResetAll, "Reset All");
            this.btnResetAll.UseVisualStyleBackColor = true;
            this.btnResetAll.Click += new System.EventHandler(this.btnResetAll_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.SystemColors.Control;
            this.btnSelect.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnSelect.ForeColor = System.Drawing.Color.Red;
            this.btnSelect.Image = global::CodeGenerator.Properties.Resources.select32;
            this.btnSelect.Location = new System.Drawing.Point(476, 76);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(41, 39);
            this.btnSelect.TabIndex = 51;
            this.toolTip1.SetToolTip(this.btnSelect, "Select");
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // frmMain
            // 
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 964);
            this.Controls.Add(this.btnResetAll);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnNone);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblTableName);
            this.Controls.Add(this.plGenerat2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvColumns);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvTables);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDatabase);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Code Generator";
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).EndInit();
            this.cmsTables.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumns)).EndInit();
            this.plGenerat2.ResumeLayout(false);
            this.gbIsExistBy.ResumeLayout(false);
            this.gbIsExistBy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsExistBy)).EndInit();
            this.cmsisExistBy.ResumeLayout(false);
            this.gbGetTableBy.ResumeLayout(false);
            this.gbGetTableBy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTableBy)).EndInit();
            this.cmsTableBy.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erIsExitsby)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTables;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvColumns;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblTableName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDataAccess;
        private System.Windows.Forms.TextBox txtBusiness;
        private System.Windows.Forms.Panel plGenerat2;
        private System.Windows.Forms.DataGridView dgvIsExistBy;
        private System.Windows.Forms.DataGridView dgvTableBy;
        private System.Windows.Forms.ComboBox cbExistBy_Column1;
        private System.Windows.Forms.ComboBox cbTableBy_Column1;
        private System.Windows.Forms.RadioButton rbtnAddNewMethods;
        private System.Windows.Forms.RadioButton rbtnFirstTime;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.ToolStripMenuItem selectToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsTables;
        private System.Windows.Forms.Button btnAddIsExist;
        private System.Windows.Forms.Button btnAddTable;
        private System.Windows.Forms.ContextMenuStrip cmsTableBy;
        private System.Windows.Forms.ToolStripMenuItem tsmiDelete;
        private System.Windows.Forms.ToolStripMenuItem tsmiReset;
        private System.Windows.Forms.ComboBox cbExistBy_Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tableby_Column1;
        private System.Windows.Forms.ContextMenuStrip cmsisExistBy;
        private System.Windows.Forms.ToolStripMenuItem tsmiDeleteIsExistBy;
        private System.Windows.Forms.ToolStripMenuItem tsmieResetIsExistBy;
        private System.Windows.Forms.ErrorProvider erIsExitsby;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsExistBy_Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsExistBy_Column2;
        private System.Windows.Forms.Button btnUncheckAll;
        private System.Windows.Forms.Button btnCheckAll;
        private System.Windows.Forms.CheckBox chkGetTableByID;
        private System.Windows.Forms.CheckBox chkIsExistByID;
        private System.Windows.Forms.CheckBox chkDelete;
        private System.Windows.Forms.CheckBox chkGetTable;
        private System.Windows.Forms.CheckBox chkFind;
        private System.Windows.Forms.CheckBox chkEdit;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnNone;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox gbGetTableBy;
        private System.Windows.Forms.GroupBox gbIsExistBy;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnCopyDataAccessLayer;
        private System.Windows.Forms.Button btnCopyBusinessLayer;
        private System.Windows.Forms.Button btClearBusiness;
        private System.Windows.Forms.Button btClearDataAccess;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnResetAll;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}