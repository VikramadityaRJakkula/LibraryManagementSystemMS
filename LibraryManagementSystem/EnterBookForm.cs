using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class EnterBookForm : Form
    {
        public EnterBookForm()
        {
            InitializeComponent();
        }

        private void EnterBookForm_Load(object sender, EventArgs e)
        {
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
            RefreshBooksPreview();
        }

        private void RefreshBooksPreview()
        {
            try
            {
                dgvRecentBooks.DataSource = DatabaseHelper.GetAllBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a book title.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Please enter the author name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return;
            }

            try
            {
                DatabaseHelper.AddBook(
                    txtTitle.Text.Trim(),
                    txtAuthor.Text.Trim(),
                    txtISBN.Text.Trim(),
                    cmbCategory.Text,
                    (int)numTotalCopies.Value
                );

                MessageBox.Show("Book saved to the library database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTitle.Clear();
                txtAuthor.Clear();
                txtISBN.Clear();
                numTotalCopies.Value = 1;
                txtTitle.Focus();
                RefreshBooksPreview();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
