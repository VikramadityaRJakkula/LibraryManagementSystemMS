using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class BooksTakenForm : Form
    {
        public BooksTakenForm()
        {
            InitializeComponent();
        }

        private void BooksTakenForm_Load(object sender, EventArgs e)
        {
            dtpDueDate.Value = DateTime.Today.AddDays(14);
            LoadUsersCombo();
            LoadBooksCombo();
            LoadBooksTakenGrid();
        }

        private void LoadUsersCombo()
        {
            string currentText = cmbUserFilter.Text;
            DataTable dtUsers = DatabaseHelper.GetDistinctBorrowers();
            cmbUserFilter.Items.Clear();
            foreach (DataRow row in dtUsers.Rows)
            {
                cmbUserFilter.Items.Add(row["UserName"].ToString());
            }
            cmbUserFilter.Text = currentText;
        }

        private void LoadBooksCombo()
        {
            DataTable dtBooks = DatabaseHelper.GetAllBooks();
            dtBooks.Columns.Add("DisplayLabel", typeof(string), "Title + ' (Available: ' + AvailableCopies + ')'");
            cmbBooks.DataSource = dtBooks;
            cmbBooks.DisplayMember = "DisplayLabel";
            cmbBooks.ValueMember = "BookId";
        }

        private void LoadBooksTakenGrid()
        {
            try
            {
                dgvBooksTaken.DataSource = DatabaseHelper.GetBooksTakenByUser(cmbUserFilter.Text, chkOnlyActive.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading borrowed books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbUserFilter_TextChanged(object sender, EventArgs e)
        {
            LoadBooksTakenGrid();
        }

        private void cmbUserFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBooksTakenGrid();
        }

        private void chkOnlyActive_CheckedChanged(object sender, EventArgs e)
        {
            LoadBooksTakenGrid();
        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            cmbUserFilter.Text = string.Empty;
            chkOnlyActive.Checked = false;
            LoadBooksTakenGrid();
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            if (cmbBooks.SelectedValue == null)
            {
                MessageBox.Show("Please select a book to issue.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBorrowerName.Text))
            {
                MessageBox.Show("Please enter the user's name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBorrowerName.Focus();
                return;
            }

            try
            {
                int bookId = Convert.ToInt32(cmbBooks.SelectedValue);
                DatabaseHelper.IssueBook(
                    bookId,
                    txtBorrowerName.Text.Trim(),
                    txtBorrowerEmail.Text.Trim(),
                    dtpDueDate.Value,
                    txtNotes.Text.Trim()
                );

                MessageBox.Show("Book issued and recorded in BooksTaken.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBorrowerName.Clear();
                txtBorrowerEmail.Clear();
                txtNotes.Clear();
                LoadUsersCombo();
                LoadBooksCombo();
                LoadBooksTakenGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to issue book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
