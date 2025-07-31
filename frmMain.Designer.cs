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
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTables = new System.Windows.Forms.DataGridView();
            this.cmsTables = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.selectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvColumns = new System.Windows.Forms.DataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblTableName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDataAccess = new System.Windows.Forms.TextBox();
            this.txtBusiness = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.plGenerat2 = new System.Windows.Forms.Panel();
            this.plCheckBoxs = new System.Windows.Forms.Panel();
            this.chkGetTableByID = new System.Windows.Forms.CheckBox();
            this.chkIsExistByID = new System.Windows.Forms.CheckBox();
            this.chkDelete = new System.Windows.Forms.CheckBox();
            this.chkGetTable = new System.Windows.Forms.CheckBox();
            this.chkFind = new System.Windows.Forms.CheckBox();
            this.chkEdit = new System.Windows.Forms.CheckBox();
            this.btnUncheckAll = new System.Windows.Forms.Button();
            this.btnCheckAll = new System.Windows.Forms.Button();
            this.cbExistBy_Column2 = new System.Windows.Forms.ComboBox();
            this.btnAddIsExist = new System.Windows.Forms.Button();
            this.btnAddTable = new System.Windows.Forms.Button();
            this.dgvIsExistBy = new System.Windows.Forms.DataGridView();
            this.IsExistBy_Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsExistBy_Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsisExistBy = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDeleteIsExistBy = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmieResetIsExistBy = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvTableBy = new System.Windows.Forms.DataGridView();
            this.Tableby_Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsTableBy = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiReset = new System.Windows.Forms.ToolStripMenuItem();
            this.label9 = new System.Windows.Forms.Label();
            this.cbExistBy_Column1 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbTableBy_Column1 = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbtnAddNewMethods = new System.Windows.Forms.RadioButton();
            this.rbtnFirstTime = new System.Windows.Forms.RadioButton();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.erIsExitsby = new System.Windows.Forms.ErrorProvider(this.components);
            this.label10 = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.btnNone = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).BeginInit();
            this.cmsTables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumns)).BeginInit();
            this.plGenerat2.SuspendLayout();
            this.plCheckBoxs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsExistBy)).BeginInit();
            this.cmsisExistBy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTableBy)).BeginInit();
            this.cmsTableBy.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erIsExitsby)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDatabase
            // 
            this.txtDatabase.Location = new System.Drawing.Point(368, 109);
            this.txtDatabase.Margin = new System.Windows.Forms.Padding(4);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(270, 26);
            this.txtDatabase.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(137, 108);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(223, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enter Database Name";
            // 
            // dgvTables
            // 
            this.dgvTables.AllowUserToAddRows = false;
            this.dgvTables.AllowUserToDeleteRows = false;
            this.dgvTables.AllowUserToOrderColumns = true;
            this.dgvTables.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvTables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTables.ContextMenuStrip = this.cmsTables;
            this.dgvTables.Location = new System.Drawing.Point(101, 262);
            this.dgvTables.MultiSelect = false;
            this.dgvTables.Name = "dgvTables";
            this.dgvTables.ReadOnly = true;
            this.dgvTables.RowHeadersWidth = 51;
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
            this.cmsTables.Size = new System.Drawing.Size(130, 32);
            // 
            // selectToolStripMenuItem
            // 
            this.selectToolStripMenuItem.Image = global::CodeGenerator.Properties.Resources.Select;
            this.selectToolStripMenuItem.Name = "selectToolStripMenuItem";
            this.selectToolStripMenuItem.Size = new System.Drawing.Size(129, 28);
            this.selectToolStripMenuItem.Text = "Select";
            this.selectToolStripMenuItem.Click += new System.EventHandler(this.tsmiSelect_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkRed;
            this.label2.Location = new System.Drawing.Point(202, 191);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tables";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkRed;
            this.label3.Location = new System.Drawing.Point(608, 231);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Columns of /table/";
            // 
            // dgvColumns
            // 
            this.dgvColumns.AllowUserToAddRows = false;
            this.dgvColumns.AllowUserToDeleteRows = false;
            this.dgvColumns.AllowUserToOrderColumns = true;
            this.dgvColumns.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvColumns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvColumns.Location = new System.Drawing.Point(612, 262);
            this.dgvColumns.MultiSelect = false;
            this.dgvColumns.Name = "dgvColumns";
            this.dgvColumns.ReadOnly = true;
            this.dgvColumns.RowHeadersWidth = 51;
            this.dgvColumns.RowTemplate.Height = 24;
            this.dgvColumns.Size = new System.Drawing.Size(385, 414);
            this.dgvColumns.TabIndex = 4;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(657, 109);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 24);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblTableName
            // 
            this.lblTableName.AutoSize = true;
            this.lblTableName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTableName.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTableName.Location = new System.Drawing.Point(791, 231);
            this.lblTableName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTableName.Name = "lblTableName";
            this.lblTableName.Size = new System.Drawing.Size(45, 20);
            this.lblTableName.TabIndex = 7;
            this.lblTableName.Text = "????";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft JhengHei UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(828, 25);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(279, 43);
            this.label4.TabIndex = 8;
            this.label4.Text = "Code Generator";
            // 
            // txtDataAccess
            // 
            this.txtDataAccess.Location = new System.Drawing.Point(952, 692);
            this.txtDataAccess.Multiline = true;
            this.txtDataAccess.Name = "txtDataAccess";
            this.txtDataAccess.ReadOnly = true;
            this.txtDataAccess.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDataAccess.Size = new System.Drawing.Size(469, 242);
            this.txtDataAccess.TabIndex = 9;
            // 
            // txtBusiness
            // 
            this.txtBusiness.Location = new System.Drawing.Point(385, 692);
            this.txtBusiness.Multiline = true;
            this.txtBusiness.Name = "txtBusiness";
            this.txtBusiness.ReadOnly = true;
            this.txtBusiness.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBusiness.Size = new System.Drawing.Size(447, 242);
            this.txtBusiness.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkRed;
            this.label5.Location = new System.Drawing.Point(278, 774);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "Business ->";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkRed;
            this.label6.Location = new System.Drawing.Point(879, 774);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "Data ->";
            // 
            // plGenerat2
            // 
            this.plGenerat2.Controls.Add(this.plCheckBoxs);
            this.plGenerat2.Controls.Add(this.btnUncheckAll);
            this.plGenerat2.Controls.Add(this.btnCheckAll);
            this.plGenerat2.Controls.Add(this.cbExistBy_Column2);
            this.plGenerat2.Controls.Add(this.btnAddIsExist);
            this.plGenerat2.Controls.Add(this.btnAddTable);
            this.plGenerat2.Controls.Add(this.dgvIsExistBy);
            this.plGenerat2.Controls.Add(this.dgvTableBy);
            this.plGenerat2.Controls.Add(this.label9);
            this.plGenerat2.Controls.Add(this.cbExistBy_Column1);
            this.plGenerat2.Controls.Add(this.label8);
            this.plGenerat2.Controls.Add(this.cbTableBy_Column1);
            this.plGenerat2.Controls.Add(this.label7);
            this.plGenerat2.Controls.Add(this.panel1);
            this.plGenerat2.Controls.Add(this.btnGenerate);
            this.plGenerat2.Enabled = false;
            this.plGenerat2.Location = new System.Drawing.Point(1017, 83);
            this.plGenerat2.Name = "plGenerat2";
            this.plGenerat2.Size = new System.Drawing.Size(853, 593);
            this.plGenerat2.TabIndex = 31;
            // 
            // plCheckBoxs
            // 
            this.plCheckBoxs.Controls.Add(this.chkGetTableByID);
            this.plCheckBoxs.Controls.Add(this.chkIsExistByID);
            this.plCheckBoxs.Controls.Add(this.chkDelete);
            this.plCheckBoxs.Controls.Add(this.chkGetTable);
            this.plCheckBoxs.Controls.Add(this.chkFind);
            this.plCheckBoxs.Controls.Add(this.chkEdit);
            this.plCheckBoxs.Location = new System.Drawing.Point(13, 166);
            this.plCheckBoxs.Name = "plCheckBoxs";
            this.plCheckBoxs.Size = new System.Drawing.Size(221, 248);
            this.plCheckBoxs.TabIndex = 51;
            // 
            // chkGetTableByID
            // 
            this.chkGetTableByID.AutoSize = true;
            this.chkGetTableByID.Checked = true;
            this.chkGetTableByID.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGetTableByID.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkGetTableByID.Location = new System.Drawing.Point(14, 174);
            this.chkGetTableByID.Name = "chkGetTableByID";
            this.chkGetTableByID.Size = new System.Drawing.Size(136, 24);
            this.chkGetTableByID.TabIndex = 42;
            this.chkGetTableByID.Text = "GetTableByID";
            this.chkGetTableByID.UseVisualStyleBackColor = true;
            // 
            // chkIsExistByID
            // 
            this.chkIsExistByID.AutoSize = true;
            this.chkIsExistByID.Checked = true;
            this.chkIsExistByID.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsExistByID.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkIsExistByID.Location = new System.Drawing.Point(14, 213);
            this.chkIsExistByID.Name = "chkIsExistByID";
            this.chkIsExistByID.Size = new System.Drawing.Size(118, 24);
            this.chkIsExistByID.TabIndex = 41;
            this.chkIsExistByID.Text = "IsExistByID";
            this.chkIsExistByID.UseVisualStyleBackColor = true;
            // 
            // chkDelete
            // 
            this.chkDelete.AutoSize = true;
            this.chkDelete.Checked = true;
            this.chkDelete.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDelete.Location = new System.Drawing.Point(14, 98);
            this.chkDelete.Name = "chkDelete";
            this.chkDelete.Size = new System.Drawing.Size(80, 24);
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
            this.chkGetTable.Location = new System.Drawing.Point(14, 136);
            this.chkGetTable.Name = "chkGetTable";
            this.chkGetTable.Size = new System.Drawing.Size(99, 24);
            this.chkGetTable.TabIndex = 39;
            this.chkGetTable.Text = "GetTable";
            this.chkGetTable.UseVisualStyleBackColor = true;
            // 
            // chkFind
            // 
            this.chkFind.AutoSize = true;
            this.chkFind.Checked = true;
            this.chkFind.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkFind.Location = new System.Drawing.Point(14, 60);
            this.chkFind.Name = "chkFind";
            this.chkFind.Size = new System.Drawing.Size(63, 24);
            this.chkFind.TabIndex = 38;
            this.chkFind.Text = "Find";
            this.chkFind.UseVisualStyleBackColor = true;
            // 
            // chkEdit
            // 
            this.chkEdit.AutoSize = true;
            this.chkEdit.Checked = true;
            this.chkEdit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkEdit.Location = new System.Drawing.Point(14, 22);
            this.chkEdit.Name = "chkEdit";
            this.chkEdit.Size = new System.Drawing.Size(206, 24);
            this.chkEdit.TabIndex = 37;
            this.chkEdit.Text = "Edit(Update , Add New)";
            this.chkEdit.UseVisualStyleBackColor = true;
            // 
            // btnUncheckAll
            // 
            this.btnUncheckAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUncheckAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUncheckAll.Location = new System.Drawing.Point(34, 486);
            this.btnUncheckAll.Name = "btnUncheckAll";
            this.btnUncheckAll.Size = new System.Drawing.Size(118, 37);
            this.btnUncheckAll.TabIndex = 50;
            this.btnUncheckAll.Text = "Uncheck All";
            this.btnUncheckAll.UseVisualStyleBackColor = false;
            this.btnUncheckAll.Click += new System.EventHandler(this.btnUncheckAll_Click);
            // 
            // btnCheckAll
            // 
            this.btnCheckAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckAll.Location = new System.Drawing.Point(34, 443);
            this.btnCheckAll.Name = "btnCheckAll";
            this.btnCheckAll.Size = new System.Drawing.Size(118, 37);
            this.btnCheckAll.TabIndex = 49;
            this.btnCheckAll.Text = "Check All";
            this.btnCheckAll.UseVisualStyleBackColor = false;
            this.btnCheckAll.Click += new System.EventHandler(this.btnCheckAll_Click);
            // 
            // cbExistBy_Column2
            // 
            this.cbExistBy_Column2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbExistBy_Column2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExistBy_Column2.FormattingEnabled = true;
            this.cbExistBy_Column2.Location = new System.Drawing.Point(558, 345);
            this.cbExistBy_Column2.Name = "cbExistBy_Column2";
            this.cbExistBy_Column2.Size = new System.Drawing.Size(175, 28);
            this.cbExistBy_Column2.TabIndex = 48;
            // 
            // btnAddIsExist
            // 
            this.btnAddIsExist.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAddIsExist.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddIsExist.FlatAppearance.BorderSize = 2;
            this.btnAddIsExist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddIsExist.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddIsExist.Location = new System.Drawing.Point(765, 337);
            this.btnAddIsExist.Name = "btnAddIsExist";
            this.btnAddIsExist.Size = new System.Drawing.Size(60, 37);
            this.btnAddIsExist.TabIndex = 47;
            this.btnAddIsExist.Text = "+Add";
            this.btnAddIsExist.UseVisualStyleBackColor = false;
            this.btnAddIsExist.Click += new System.EventHandler(this.btnAddIsExist_Click);
            // 
            // btnAddTable
            // 
            this.btnAddTable.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAddTable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddTable.FlatAppearance.BorderSize = 2;
            this.btnAddTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTable.Location = new System.Drawing.Point(765, 157);
            this.btnAddTable.Name = "btnAddTable";
            this.btnAddTable.Size = new System.Drawing.Size(60, 37);
            this.btnAddTable.TabIndex = 46;
            this.btnAddTable.Text = "+Add";
            this.btnAddTable.UseVisualStyleBackColor = false;
            this.btnAddTable.Click += new System.EventHandler(this.btnAddTable_Click);
            // 
            // dgvIsExistBy
            // 
            this.dgvIsExistBy.AllowUserToAddRows = false;
            this.dgvIsExistBy.AllowUserToDeleteRows = false;
            this.dgvIsExistBy.AllowUserToOrderColumns = true;
            this.dgvIsExistBy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIsExistBy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IsExistBy_Column1,
            this.IsExistBy_Column2});
            this.dgvIsExistBy.ContextMenuStrip = this.cmsisExistBy;
            this.dgvIsExistBy.Location = new System.Drawing.Point(349, 379);
            this.dgvIsExistBy.MultiSelect = false;
            this.dgvIsExistBy.Name = "dgvIsExistBy";
            this.dgvIsExistBy.ReadOnly = true;
            this.dgvIsExistBy.RowHeadersWidth = 51;
            this.dgvIsExistBy.RowTemplate.Height = 24;
            this.dgvIsExistBy.Size = new System.Drawing.Size(393, 120);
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
            this.cmsisExistBy.Size = new System.Drawing.Size(134, 60);
            // 
            // tsmiDeleteIsExistBy
            // 
            this.tsmiDeleteIsExistBy.Image = global::CodeGenerator.Properties.Resources.DeleteRow;
            this.tsmiDeleteIsExistBy.Name = "tsmiDeleteIsExistBy";
            this.tsmiDeleteIsExistBy.Size = new System.Drawing.Size(133, 28);
            this.tsmiDeleteIsExistBy.Text = "Delete";
            this.tsmiDeleteIsExistBy.Click += new System.EventHandler(this.tsmiDeleteIsExistBy_Click);
            // 
            // tsmieResetIsExistBy
            // 
            this.tsmieResetIsExistBy.Image = global::CodeGenerator.Properties.Resources.Reset;
            this.tsmieResetIsExistBy.Name = "tsmieResetIsExistBy";
            this.tsmieResetIsExistBy.Size = new System.Drawing.Size(133, 28);
            this.tsmieResetIsExistBy.Text = "Reset";
            this.tsmieResetIsExistBy.Click += new System.EventHandler(this.tsmieResetIsExistBy_Click);
            // 
            // dgvTableBy
            // 
            this.dgvTableBy.AllowUserToAddRows = false;
            this.dgvTableBy.AllowUserToDeleteRows = false;
            this.dgvTableBy.AllowUserToOrderColumns = true;
            this.dgvTableBy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTableBy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Tableby_Column1});
            this.dgvTableBy.ContextMenuStrip = this.cmsTableBy;
            this.dgvTableBy.Location = new System.Drawing.Point(419, 211);
            this.dgvTableBy.MultiSelect = false;
            this.dgvTableBy.Name = "dgvTableBy";
            this.dgvTableBy.ReadOnly = true;
            this.dgvTableBy.RowHeadersWidth = 51;
            this.dgvTableBy.RowTemplate.Height = 24;
            this.dgvTableBy.Size = new System.Drawing.Size(226, 122);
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
            this.cmsTableBy.Size = new System.Drawing.Size(134, 60);
            // 
            // tsmiDelete
            // 
            this.tsmiDelete.Image = global::CodeGenerator.Properties.Resources.DeleteRow;
            this.tsmiDelete.Name = "tsmiDelete";
            this.tsmiDelete.Size = new System.Drawing.Size(133, 28);
            this.tsmiDelete.Text = "Delete";
            this.tsmiDelete.Click += new System.EventHandler(this.tsmiDeleteTableBy_Click);
            // 
            // tsmiReset
            // 
            this.tsmiReset.Image = global::CodeGenerator.Properties.Resources.Reset;
            this.tsmiReset.Name = "tsmiReset";
            this.tsmiReset.Size = new System.Drawing.Size(133, 28);
            this.tsmiReset.Text = "Reset";
            this.tsmiReset.Click += new System.EventHandler(this.tsmiResetTableBy_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(240, 343);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 24);
            this.label9.TabIndex = 43;
            this.label9.Text = "Is Exist By";
            // 
            // cbExistBy_Column1
            // 
            this.cbExistBy_Column1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbExistBy_Column1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExistBy_Column1.FormattingEnabled = true;
            this.cbExistBy_Column1.Location = new System.Drawing.Point(349, 345);
            this.cbExistBy_Column1.Name = "cbExistBy_Column1";
            this.cbExistBy_Column1.Size = new System.Drawing.Size(175, 28);
            this.cbExistBy_Column1.TabIndex = 42;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(265, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(118, 24);
            this.label8.TabIndex = 41;
            this.label8.Text = "Get Table By";
            // 
            // cbTableBy_Column1
            // 
            this.cbTableBy_Column1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbTableBy_Column1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTableBy_Column1.FormattingEnabled = true;
            this.cbTableBy_Column1.Location = new System.Drawing.Point(419, 166);
            this.cbTableBy_Column1.Name = "cbTableBy_Column1";
            this.cbTableBy_Column1.Size = new System.Drawing.Size(226, 28);
            this.cbTableBy_Column1.TabIndex = 40;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(68, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(136, 24);
            this.label7.TabIndex = 39;
            this.label7.Text = "Generate Type";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbtnAddNewMethods);
            this.panel1.Controls.Add(this.rbtnFirstTime);
            this.panel1.Location = new System.Drawing.Point(34, 53);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(643, 70);
            this.panel1.TabIndex = 38;
            // 
            // rbtnAddNewMethods
            // 
            this.rbtnAddNewMethods.AutoSize = true;
            this.rbtnAddNewMethods.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbtnAddNewMethods.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnAddNewMethods.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.rbtnAddNewMethods.Location = new System.Drawing.Point(356, 18);
            this.rbtnAddNewMethods.Name = "rbtnAddNewMethods";
            this.rbtnAddNewMethods.Size = new System.Drawing.Size(226, 30);
            this.rbtnAddNewMethods.TabIndex = 18;
            this.rbtnAddNewMethods.Text = "Add New Methods";
            this.rbtnAddNewMethods.UseVisualStyleBackColor = true;
            // 
            // rbtnFirstTime
            // 
            this.rbtnFirstTime.AutoSize = true;
            this.rbtnFirstTime.Checked = true;
            this.rbtnFirstTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbtnFirstTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnFirstTime.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.rbtnFirstTime.Location = new System.Drawing.Point(98, 18);
            this.rbtnFirstTime.Name = "rbtnFirstTime";
            this.rbtnFirstTime.Size = new System.Drawing.Size(139, 30);
            this.rbtnFirstTime.TabIndex = 17;
            this.rbtnFirstTime.TabStop = true;
            this.rbtnFirstTime.Text = "First Time";
            this.rbtnFirstTime.UseVisualStyleBackColor = true;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.GreenYellow;
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatAppearance.BorderSize = 2;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerate.Location = new System.Drawing.Point(272, 519);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(162, 52);
            this.btnGenerate.TabIndex = 37;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // erIsExitsby
            // 
            this.erIsExitsby.ContainerControl = this;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(98, 231);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(155, 18);
            this.label10.TabIndex = 32;
            this.label10.Text = "Filter by Table Name : ";
            // 
            // txtFilter
            // 
            this.txtFilter.Enabled = false;
            this.txtFilter.Location = new System.Drawing.Point(248, 226);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(155, 26);
            this.txtFilter.TabIndex = 33;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            // 
            // btnNone
            // 
            this.btnNone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNone.Enabled = false;
            this.btnNone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNone.Location = new System.Drawing.Point(419, 223);
            this.btnNone.Name = "btnNone";
            this.btnNone.Size = new System.Drawing.Size(67, 37);
            this.btnNone.TabIndex = 50;
            this.btnNone.Text = "None";
            this.btnNone.UseVisualStyleBackColor = false;
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSelect.Location = new System.Drawing.Point(738, 108);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(75, 27);
            this.btnSelect.TabIndex = 51;
            this.btnSelect.Text = "Select";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // frmMain
            // 
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1899, 946);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnNone);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblTableName);
            this.Controls.Add(this.plGenerat2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtBusiness);
            this.Controls.Add(this.txtDataAccess);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvColumns);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvTables);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDatabase);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).EndInit();
            this.cmsTables.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumns)).EndInit();
            this.plGenerat2.ResumeLayout(false);
            this.plGenerat2.PerformLayout();
            this.plCheckBoxs.ResumeLayout(false);
            this.plCheckBoxs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsExistBy)).EndInit();
            this.cmsisExistBy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTableBy)).EndInit();
            this.cmsTableBy.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erIsExitsby)).EndInit();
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
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel plGenerat2;
        private System.Windows.Forms.DataGridView dgvIsExistBy;
        private System.Windows.Forms.DataGridView dgvTableBy;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbExistBy_Column1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbTableBy_Column1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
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
        private System.Windows.Forms.Panel plCheckBoxs;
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
    }
}