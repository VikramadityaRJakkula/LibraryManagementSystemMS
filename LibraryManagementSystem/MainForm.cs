using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadBooksGrid();
        }

        private void LoadBooksGrid()
        {
            try
            {
                var dt = DatabaseHelper.GetAllBooks(txtSearch.Text);
                dgvBooks.DataSource = dt;
                lblStatus.Text = $"Books loaded: {dt.Rows.Count} | DB: library";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "DB Connection Error";
                MessageBox.Show(
                    "Unable to load books from SQL Server.\nCheck App.config connection string and ensure the 'library' database exists.\n\nDetails: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnEnterBook_Click(object sender, EventArgs e)
        {
            using (var form = new EnterBookForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadBooksGrid();
                }
            }
        }

        private void btnBooksTaken_Click(object sender, EventArgs e)
        {
            using (var form = new BooksTakenForm())
            {
                form.ShowDialog(this);
                LoadBooksGrid();
            }
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            using (var form = new ReturnBookForm())
            {
                form.ShowDialog(this);
                LoadBooksGrid();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooksGrid();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            string error;
            if (DatabaseHelper.TestConnection(out error))
            {
                MessageBox.Show("Successfully connected to SQL Server ('library' database).", "Connection Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooksGrid();
            }
            else
            {
                MessageBox.Show("Connection failed:\n" + error, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadBooksGrid();
        }
    }
}
