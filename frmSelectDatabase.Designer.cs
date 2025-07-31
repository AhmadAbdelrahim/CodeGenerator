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
            this.dgvDadabases.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvDadabases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDadabases.ContextMenuStrip = this.cmsDatabases;
            this.dgvDadabases.Location = new System.Drawing.Point(115, 55);
            this.dgvDadabases.MultiSelect = false;
            this.dgvDadabases.Name = "dgvDadabases";
            this.dgvDadabases.ReadOnly = true;
            this.dgvDadabases.RowHeadersWidth = 51;
            this.dgvDadabases.RowTemplate.Height = 24;
            this.dgvDadabases.Size = new System.Drawing.Size(345, 414);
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
            this.cmsDatabases.Size = new System.Drawing.Size(130, 32);
            // 
            // selectToolStripMenuItem
            // 
            this.selectToolStripMenuItem.Image = global::CodeGenerator.Properties.Resources.Select;
            this.selectToolStripMenuItem.Name = "selectToolStripMenuItem";
            this.selectToolStripMenuItem.Size = new System.Drawing.Size(129, 28);
            this.selectToolStripMenuItem.Text = "Select";
            this.selectToolStripMenuItem.Click += new System.EventHandler(this.selectToolStripMenuItem_Click);
            // 
            // lblDatabases
            // 
            this.lblDatabases.AutoSize = true;
            this.lblDatabases.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatabases.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDatabases.Location = new System.Drawing.Point(226, 9);
            this.lblDatabases.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatabases.Name = "lblDatabases";
            this.lblDatabases.Size = new System.Drawing.Size(115, 25);
            this.lblDatabases.TabIndex = 4;
            this.lblDatabases.Text = "Databases";
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(336, 490);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(124, 41);
            this.button1.TabIndex = 5;
            this.button1.Text = " Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.Location = new System.Drawing.Point(145, 490);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(124, 41);
            this.btnSelect.TabIndex = 6;
            this.btnSelect.Text = "Select";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // frmSelectDatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 543);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblDatabases);
            this.Controls.Add(this.dgvDadabases);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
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