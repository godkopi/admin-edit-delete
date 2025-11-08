using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace admin_edit_delete
{
    public partial class Manage_copy : Form
    {
        private int bookId;
        private string bookTitle;
        public Manage_copy(int bookId, string bookTitle)
        {
            InitializeComponent();
            this.bookId = bookId;
            this.bookTitle = bookTitle;

            lblBookTitle.Text = "Managing copies for: " + bookTitle;
            LoadCopies();
            
        }

        private void LoadCopies()
        {
            using (MySqlConnection conn = new MySqlConnection(connector.connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT copy_id, status, borrower_id, date_borrow, date_return FROM tbl_book_copies WHERE book_id=@id", conn);
                cmd.Parameters.AddWithValue("@id", bookId);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connector.connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO tbl_book_copies (book_id, status) VALUES (@id, 'AVAILABLE')", conn);
                cmd.Parameters.AddWithValue("@id", bookId);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            MessageBox.Show("New book copy added!");
            LoadCopies();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a copy to update.");
                return;
            }

            if (cbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a status first.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int copyId = Convert.ToInt32(row.Cells["copy_id"].Value);
            string  newStatus = cbStatus.SelectedItem.ToString();

            using (MySqlConnection conn = new MySqlConnection(connector.connectionString))
            {
                conn.Open();

                string sql;

                if (newStatus == "AVAILABLE")
                {
                    // Reset fields if the book becomes available again
                    sql = @"UPDATE tbl_book_copies 
                    SET status = 'AVAILABLE',
                        borrower_id = NULL,
                        date_borrow = NULL,
                        date_return = NULL,
                        lost_date = NULL,
                        fine = 0
                    WHERE copy_id = @id";
                }
                else
                {
                    // Normal status update
                    sql = @"UPDATE tbl_book_copies 
                    SET status = @status 
                    WHERE copy_id = @id";
                }

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                if (newStatus != "AVAILABLE")
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                }
                cmd.Parameters.AddWithValue("@id", copyId);
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Book copy status updated!");
            LoadCopies();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a copy to delete.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int copyId = Convert.ToInt32(row.Cells["copy_id"].Value);

            DialogResult result = MessageBox.Show("Are you sure you want to delete this copy?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connector.connectionString))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "DELETE FROM tbl_book_copies WHERE copy_id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", copyId);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Book copy deleted!");
                LoadCopies();
            }
        }
    }
}
