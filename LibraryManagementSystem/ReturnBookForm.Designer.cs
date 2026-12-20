namespace LibraryManagementSystem
{
    partial class ReturnBookForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.DataGridView dgvActiveTaken;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbCondition;
        private System.Windows.Forms.Label lblFine;
        private System.Windows.Forms.NumericUpDown numFine;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnMarkReturned;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.DataGridView dgvReturnedHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFilter = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.dgvActiveTaken = new System.Windows.Forms.DataGridView();
            this.lblCondition = new System.Windows.Forms.Label();
            this.cmbCondition = new System.Windows.Forms.ComboBox();
            this.lblFine = new System.Windows.Forms.Label();
            this.numFine = new System.Windows.Forms.NumericUpDown();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnMarkReturned = new System.Windows.Forms.Button();
            this.lblHistory = new System.Windows.Forms.Label();
            this.dgvReturnedHistory = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveTaken)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnedHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFilter.Location = new System.Drawing.Point(18, 18);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(149, 17);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "Filter Active Loans (User/Book):";
            // 
            // txtFilter
            // 
            this.txtFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFilter.Location = new System.Drawing.Point(175, 15);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(260, 24);
            this.txtFilter.TabIndex = 1;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            // 
            // dgvActiveTaken
            // 
            this.dgvActiveTaken.AllowUserToAddRows = false;
            this.dgvActiveTaken.AllowUserToDeleteRows = false;
            this.dgvActiveTaken.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActiveTaken.BackgroundColor = System.Drawing.Color.White;
            this.dgvActiveTaken.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActiveTaken.Location = new System.Drawing.Point(18, 48);
            this.dgvActiveTaken.MultiSelect = false;
            this.dgvActiveTaken.Name = "dgvActiveTaken";
            this.dgvActiveTaken.ReadOnly = true;
            this.dgvActiveTaken.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveTaken.Size = new System.Drawing.Size(920, 175);
            this.dgvActiveTaken.TabIndex = 2;
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCondition.Location = new System.Drawing.Point(18, 238);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(68, 17);
            this.lblCondition.TabIndex = 3;
            this.lblCondition.Text = "Condition";
            // 
            // cmbCondition
            // 
            this.cmbCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCondition.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCondition.Items.AddRange(new object[] { "Good", "Fair", "Damaged" });
            this.cmbCondition.Location = new System.Drawing.Point(92, 235);
            this.cmbCondition.Name = "cmbCondition";
            this.cmbCondition.Size = new System.Drawing.Size(115, 25);
            this.cmbCondition.TabIndex = 4;
            // 
            // lblFine
            // 
            this.lblFine.AutoSize = true;
            this.lblFine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFine.Location = new System.Drawing.Point(222, 238);
            this.lblFine.Name = "lblFine";
            this.lblFine.Size = new System.Drawing.Size(34, 17);
            this.lblFine.TabIndex = 5;
            this.lblFine.Text = "Fine";
            // 
            // numFine
            // 
            this.numFine.DecimalPlaces = 2;
            this.numFine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numFine.Location = new System.Drawing.Point(262, 236);
            this.numFine.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numFine.Name = "numFine";
            this.numFine.Size = new System.Drawing.Size(95, 24);
            this.numFine.TabIndex = 6;
            // 
            // lblReturnDate
            // 
            this.lblReturnDate.AutoSize = true;
            this.lblReturnDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblReturnDate.Location = new System.Drawing.Point(372, 238);
            this.lblReturnDate.Name = "lblReturnDate";
            this.lblReturnDate.Size = new System.Drawing.Size(80, 17);
            this.lblReturnDate.TabIndex = 7;
            this.lblReturnDate.Text = "Return Date";
            // 
            // dtpReturnDate
            // 
            this.dtpReturnDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReturnDate.Location = new System.Drawing.Point(456, 235);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(120, 24);
            this.dtpReturnDate.TabIndex = 8;
            // 
            // lblRemarks
            // 
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRemarks.Location = new System.Drawing.Point(588, 238);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(61, 17);
            this.lblRemarks.TabIndex = 9;
            this.lblRemarks.Text = "Remarks";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRemarks.Location = new System.Drawing.Point(652, 235);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(135, 24);
            this.txtRemarks.TabIndex = 10;
            // 
            // btnMarkReturned
            // 
            this.btnMarkReturned.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.btnMarkReturned.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkReturned.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMarkReturned.ForeColor = System.Drawing.Color.White;
            this.btnMarkReturned.Location = new System.Drawing.Point(796, 232);
            this.btnMarkReturned.Name = "btnMarkReturned";
            this.btnMarkReturned.Size = new System.Drawing.Size(142, 31);
            this.btnMarkReturned.TabIndex = 11;
            this.btnMarkReturned.Text = "Mark Returned";
            this.btnMarkReturned.UseVisualStyleBackColor = false;
            this.btnMarkReturned.Click += new System.EventHandler(this.btnMarkReturned_Click);
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHistory.Location = new System.Drawing.Point(18, 276);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(166, 17);
            this.lblHistory.TabIndex = 12;
            this.lblHistory.Text = "Returned Books History";
            // 
            // dgvReturnedHistory
            // 
            this.dgvReturnedHistory.AllowUserToAddRows = false;
            this.dgvReturnedHistory.AllowUserToDeleteRows = false;
            this.dgvReturnedHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReturnedHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvReturnedHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReturnedHistory.Location = new System.Drawing.Point(18, 298);
            this.dgvReturnedHistory.Name = "dgvReturnedHistory";
            this.dgvReturnedHistory.ReadOnly = true;
            this.dgvReturnedHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReturnedHistory.Size = new System.Drawing.Size(920, 190);
            this.dgvReturnedHistory.TabIndex = 13;
            // 
            // ReturnBookForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(956, 505);
            this.Controls.Add(this.dgvReturnedHistory);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.btnMarkReturned);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.lblRemarks);
            this.Controls.Add(this.dtpReturnDate);
            this.Controls.Add(this.lblReturnDate);
            this.Controls.Add(this.numFine);
            this.Controls.Add(this.lblFine);
            this.Controls.Add(this.cmbCondition);
            this.Controls.Add(this.lblCondition);
            this.Controls.Add(this.dgvActiveTaken);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.lblFilter);
            this.Name = "ReturnBookForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Update Book Return";
            this.Load += new System.EventHandler(this.ReturnBookForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveTaken)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnedHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
