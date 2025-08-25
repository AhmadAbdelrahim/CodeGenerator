namespace CodeGenerator
{
    partial class frmSelectDatabase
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
            this.dgvDadabases = new System.Windows.Forms.DataGridView();
            this.cmsDatabases = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.selectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblDatabases = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDadabases)).BeginInit();
            this.cmsDatabases.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDadabases
            // 
            this.dgvDadabases.AllowUserToAddRows = false;
            this.dgvDadabases.AllowUserToDeleteRows = false;
            this.dgvDadabases.AllowUserToOrderColumns = true;
            this.dgvDadabases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDadabases.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDadabases.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvDadabases.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDadabases.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDadabases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDadabases.ContextMenuStrip = this.cmsDatabases;
            this.dgvDadabases.Location = new System.Drawing.Point(14, 62);
            this.dgvDadabases.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDadabases.MultiSelect = false;
            this.dgvDadabases.Name = "dgvDadabases";
            this.dgvDadabases.ReadOnly = true;
            this.dgvDadabases.RowHeadersWidth = 30;
            this.dgvDadabases.RowTemplate.Height = 24;
            this.dgvDadabases.Size = new System.Drawing.Size(561, 520);
            this.dgvDadabases.TabIndex = 3;
            this.dgvDadabases.DoubleClick += new System.EventHandler(this.dgvDadabases_DoubleClick);
            // 
            // cmsDatabases
            // 
            this.cmsDatabases.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmsDatabases.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsDatabases.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selectToolStripMenuItem});
            this.cmsDatabases.Name = "cmsTables";
            this.cmsDatabases.Size = new System.Drawing.Size(118, 30);
            // 
            // selectToolStripMenuItem
            // 
            this.selectToolStripMenuItem.Image = global::CodeGenerator.Properties.Resources.Select;
            this.selectToolStripMenuItem.Name = "selectToolStripMenuItem";
            this.selectToolStripMenuItem.Size = new System.Drawing.Size(117, 26);
            this.selectToolStripMenuItem.Text = "Select";
            this.selectToolStripMenuItem.Click += new System.EventHandler(this.selectToolStripMenuItem_Click);
            // 
            // lblDatabases
            // 
            this.lblDatabases.AutoSize = true;
            this.lblDatabases.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatabases.ForeColor = System.Drawing.Color.DarkRed;
            this.lblDatabases.Location = new System.Drawing.Point(236, 10);
            this.lblDatabases.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDatabases.Name = "lblDatabases";
            this.lblDatabases.Size = new System.Drawing.Size(117, 29);
            this.lblDatabases.TabIndex = 4;
            this.lblDatabases.Text = "Databases";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(387, 598);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 46);
            this.button1.TabIndex = 5;
            this.button1.Text = " Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.ForeColor = System.Drawing.Color.Red;
            this.btnSelect.Location = new System.Drawing.Point(65, 598);
            this.btnSelect.Margin = new System.Windows.Forms.Padding(2);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(123, 46);
            this.btnSelect.TabIndex = 6;
            this.btnSelect.Text = "Select";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // frmSelectDatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 670);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblDatabases);
            this.Controls.Add(this.dgvDadabases);
            this.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "frmSelectDatabase";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Database";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDadabases)).EndInit();
            this.cmsDatabases.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDadabases;
        private System.Windows.Forms.Label lblDatabases;
        private System.Windows.Forms.ContextMenuStrip cmsDatabases;
        private System.Windows.Forms.ToolStripMenuItem selectToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSelect;
    }
}