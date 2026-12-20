namespace LibraryManagementSystem
{
    partial class BooksTakenForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cmbUserFilter;
        private System.Windows.Forms.CheckBox chkOnlyActive;
        private System.Windows.Forms.Button btnSearchUser;
        private System.Windows.Forms.DataGridView dgvBooksTaken;
        private System.Windows.Forms.GroupBox grpIssueBook;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.ComboBox cmbBooks;
        private System.Windows.Forms.Label lblBorrowerName;
        private System.Windows.Forms.TextBox txtBorrowerName;
        private System.Windows.Forms.Label lblBorrowerEmail;
        private System.Windows.Forms.TextBox txtBorrowerEmail;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnIssueBook;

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
            this.lblUser = new System.Windows.Forms.Label();
            this.cmbUserFilter = new System.Windows.Forms.ComboBox();
            this.chkOnlyActive = new System.Windows.Forms.CheckBox();
            this.btnSearchUser = new System.Windows.Forms.Button();
            this.dgvBooksTaken = new System.Windows.Forms.DataGridView();
            this.grpIssueBook = new System.Windows.Forms.GroupBox();
            this.lblBook = new System.Windows.Forms.Label();
            this.cmbBooks = new System.Windows.Forms.ComboBox();
            this.lblBorrowerName = new System.Windows.Forms.Label();
            this.txtBorrowerName = new System.Windows.Forms.TextBox();
            this.lblBorrowerEmail = new System.Windows.Forms.Label();
            this.txtBorrowerEmail = new System.Windows.Forms.TextBox();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnIssueBook = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooksTaken)).BeginInit();
            this.grpIssueBook.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUser.Location = new System.Drawing.Point(18, 20);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(74, 17);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "User Name:";
            // 
            // cmbUserFilter
            // 
            this.cmbUserFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbUserFilter.Location = new System.Drawing.Point(98, 17);
            this.cmbUserFilter.Name = "cmbUserFilter";
            this.cmbUserFilter.Size = new System.Drawing.Size(220, 25);
            this.cmbUserFilter.TabIndex = 1;
            this.cmbUserFilter.TextChanged += new System.EventHandler(this.cmbUserFilter_TextChanged);
            this.cmbUserFilter.SelectedIndexChanged += new System.EventHandler(this.cmbUserFilter_SelectedIndexChanged);
            // 
            // chkOnlyActive
            // 
            this.chkOnlyActive.AutoSize = true;
            this.chkOnlyActive.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkOnlyActive.Location = new System.Drawing.Point(332, 20);
            this.chkOnlyActive.Name = "chkOnlyActive";
            this.chkOnlyActive.Size = new System.Drawing.Size(172, 21);
            this.chkOnlyActive.TabIndex = 2;
            this.chkOnlyActive.Text = "Only Unreturned (Active)";
            this.chkOnlyActive.CheckedChanged += new System.EventHandler(this.chkOnlyActive_CheckedChanged);
            // 
            // btnSearchUser
            // 
            this.btnSearchUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSearchUser.Location = new System.Drawing.Point(516, 15);
            this.btnSearchUser.Name = "btnSearchUser";
            this.btnSearchUser.Size = new System.Drawing.Size(95, 29);
            this.btnSearchUser.TabIndex = 3;
            this.btnSearchUser.Text = "Show All";
            this.btnSearchUser.Click += new System.EventHandler(this.btnSearchUser_Click);
            // 
            // dgvBooksTaken
            // 
            this.dgvBooksTaken.AllowUserToAddRows = false;
            this.dgvBooksTaken.AllowUserToDeleteRows = false;
            this.dgvBooksTaken.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooksTaken.BackgroundColor = System.Drawing.Color.White;
            this.dgvBooksTaken.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooksTaken.Location = new System.Drawing.Point(18, 56);
            this.dgvBooksTaken.Name = "dgvBooksTaken";
            this.dgvBooksTaken.ReadOnly = true;
            this.dgvBooksTaken.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooksTaken.Size = new System.Drawing.Size(920, 250);
            this.dgvBooksTaken.TabIndex = 4;
            // 
            // grpIssueBook
            // 
            this.grpIssueBook.Controls.Add(this.btnIssueBook);
            this.grpIssueBook.Controls.Add(this.txtNotes);
            this.grpIssueBook.Controls.Add(this.lblNotes);
            this.grpIssueBook.Controls.Add(this.dtpDueDate);
            this.grpIssueBook.Controls.Add(this.lblDueDate);
            this.grpIssueBook.Controls.Add(this.txtBorrowerEmail);
            this.grpIssueBook.Controls.Add(this.lblBorrowerEmail);
            this.grpIssueBook.Controls.Add(this.txtBorrowerName);
            this.grpIssueBook.Controls.Add(this.lblBorrowerName);
            this.grpIssueBook.Controls.Add(this.cmbBooks);
            this.grpIssueBook.Controls.Add(this.lblBook);
            this.grpIssueBook.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpIssueBook.Location = new System.Drawing.Point(18, 318);
            this.grpIssueBook.Name = "grpIssueBook";
            this.grpIssueBook.Size = new System.Drawing.Size(920, 165);
            this.grpIssueBook.TabIndex = 5;
            this.grpIssueBook.TabStop = false;
            this.grpIssueBook.Text = "Issue Book to User (Writes to BooksTaken & Decrements AvailableCopies)";
            // 
            // lblBook
            // 
            this.lblBook.AutoSize = true;
            this.lblBook.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBook.Location = new System.Drawing.Point(16, 34);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(44, 17);
            this.lblBook.TabIndex = 0;
            this.lblBook.Text = "Book *";
            // 
            // cmbBooks
            // 
            this.cmbBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBooks.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbBooks.Location = new System.Drawing.Point(125, 31);
            this.cmbBooks.Name = "cmbBooks";
            this.cmbBooks.Size = new System.Drawing.Size(340, 25);
            this.cmbBooks.TabIndex = 1;
            // 
            // lblBorrowerName
            // 
            this.lblBorrowerName.AutoSize = true;
            this.lblBorrowerName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBorrowerName.Location = new System.Drawing.Point(485, 34);
            this.lblBorrowerName.Name = "lblBorrowerName";
            this.lblBorrowerName.Size = new System.Drawing.Size(81, 17);
            this.lblBorrowerName.TabIndex = 2;
            this.lblBorrowerName.Text = "User Name *";
            // 
            // txtBorrowerName
            // 
            this.txtBorrowerName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBorrowerName.Location = new System.Drawing.Point(580, 31);
            this.txtBorrowerName.Name = "txtBorrowerName";
            this.txtBorrowerName.Size = new System.Drawing.Size(315, 24);
            this.txtBorrowerName.TabIndex = 3;
            // 
            // lblBorrowerEmail
            // 
            this.lblBorrowerEmail.AutoSize = true;
            this.lblBorrowerEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBorrowerEmail.Location = new System.Drawing.Point(16, 74);
            this.lblBorrowerEmail.Name = "lblBorrowerEmail";
            this.lblBorrowerEmail.Size = new System.Drawing.Size(72, 17);
            this.lblBorrowerEmail.TabIndex = 4;
            this.lblBorrowerEmail.Text = "User Email";
            // 
            // txtBorrowerEmail
            // 
            this.txtBorrowerEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBorrowerEmail.Location = new System.Drawing.Point(125, 71);
            this.txtBorrowerEmail.Name = "txtBorrowerEmail";
            this.txtBorrowerEmail.Size = new System.Drawing.Size(220, 24);
            this.txtBorrowerEmail.TabIndex = 5;
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDueDate.Location = new System.Drawing.Point(365, 74);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(68, 17);
            this.lblDueDate.TabIndex = 6;
            this.lblDueDate.Text = "Due Date";
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDueDate.Location = new System.Drawing.Point(440, 71);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(130, 24);
            this.dtpDueDate.TabIndex = 7;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNotes.Location = new System.Drawing.Point(585, 74);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(44, 17);
            this.lblNotes.TabIndex = 8;
            this.lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNotes.Location = new System.Drawing.Point(635, 71);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(260, 24);
            this.txtNotes.TabIndex = 9;
            // 
            // btnIssueBook
            // 
            this.btnIssueBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnIssueBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssueBook.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnIssueBook.ForeColor = System.Drawing.Color.White;
            this.btnIssueBook.Location = new System.Drawing.Point(125, 112);
            this.btnIssueBook.Name = "btnIssueBook";
            this.btnIssueBook.Size = new System.Drawing.Size(150, 34);
            this.btnIssueBook.TabIndex = 10;
            this.btnIssueBook.Text = "Issue Book";
            this.btnIssueBook.UseVisualStyleBackColor = false;
            this.btnIssueBook.Click += new System.EventHandler(this.btnIssueBook_Click);
            // 
            // BooksTakenForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(956, 502);
            this.Controls.Add(this.grpIssueBook);
            this.Controls.Add(this.dgvBooksTaken);
            this.Controls.Add(this.btnSearchUser);
            this.Controls.Add(this.chkOnlyActive);
            this.Controls.Add(this.cmbUserFilter);
            this.Controls.Add(this.lblUser);
            this.Name = "BooksTakenForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Books Taken by User";
            this.Load += new System.EventHandler(this.BooksTakenForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooksTaken)).EndInit();
            this.grpIssueBook.ResumeLayout(false);
            this.grpIssueBook.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
