using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class ReturnBookForm : Form
    {
        public ReturnBookForm()
        {
            InitializeComponent();
        }

        private void ReturnBookForm_Load(object sender, EventArgs e)
        {
            cmbCondition.SelectedIndex = 0;
            dtpReturnDate.Value = DateTime.Today;
            RefreshGrids();
        }

        private void RefreshGrids()
        {
            try
            {
                dgvActiveTaken.DataSource = DatabaseHelper.GetActiveBorrowedBooksForReturn(txtFilter.Text);
                dgvReturnedHistory.DataSource = DatabaseHelper.GetReturnedBooksHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading return records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            RefreshGrids();
        }

        private void btnMarkReturned_Click(object sender, EventArgs e)
        {
            if (dgvActiveTaken.CurrentRow == null)
            {
                MessageBox.Show("Please select an active borrowed book row first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int takenId = Convert.ToInt32(dgvActiveTaken.CurrentRow.Cells["TakenId"].Value);
                DatabaseHelper.RecordBookReturn(
                    takenId,
                    dtpReturnDate.Value,
                    cmbCondition.Text,
                    numFine.Value,
                    txtRemarks.Text.Trim()
                );

                MessageBox.Show("Book return recorded and available copies updated.", "Return Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRemarks.Clear();
                numFine.Value = 0;
                RefreshGrids();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update return: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
