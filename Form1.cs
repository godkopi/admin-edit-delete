using MySql.Data.MySqlClient;
using System.Data;

namespace admin_edit_delete
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadBook();
        }

        private void LoadBook(string keyword = "", string category = "All")
        {
            string sql = $"SELECT b.book_id, b.title, b.author, b.genre, b.publication_year, " +
             $"(SELECT COUNT(*) FROM tbl_book_copies bc WHERE bc.book_id = b.book_id AND bc.status = 'AVAILABLE') AS available_copies " +
             $"FROM tbl_books b";

            if (!string.IsNullOrEmpty(keyword))
            {
                if (category == "All")
                {
                    sql += " WHERE b.title LIKE @keyword OR b.author LIKE @keyword OR b.genre LIKE @keyword";
                }
                else if (category == "Title")
                {
                    sql += " WHERE b.title LIKE @keyword";
                }
                else if (category == "Author")
                {
                    sql += " WHERE b.author LIKE @keyword";
                }
                else if (category == "Genre")
                {
                    sql += " WHERE b.genre LIKE @keyword";
                }
            }
            using (MySqlConnection conn = new MySqlConnection(connector.connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(keyword))
                {
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                }

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.ClearSelection();
                conn.Close();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to edit.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["book_id"].Value);
            string title = row.Cells["title"].Value.ToString();
            string author = row.Cells["author"].Value.ToString();
            string genre = row.Cells["genre"].Value.ToString();
            int year = Convert.ToInt32(row.Cells["publication_year"].Value);

            Edit editForm = new Edit(bookId, title, author, genre, year);
            editForm.ShowDialog();
            LoadBook();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a book first.");
                return;
            }

            int bookId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["book_id"].Value);
            String bookTitle = dataGridView1.SelectedRows[0].Cells["title"].Value.ToString();
            Manage_copy manageForm = new Manage_copy(bookId, bookTitle);
            manageForm.ShowDialog();
            LoadBook();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to delete.");
                return;
            }

            // Get selected book details
            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["book_id"].Value);
            string title = row.Cells["title"].Value.ToString();

            // Confirm delete
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{title}' and all its copies?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );


            if (result == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connector.connectionString))
                {
                    conn.Open();

                    try
                    {
                        //Deletebookcopies
                        MySqlCommand delCopies = new MySqlCommand(
                            "DELETE FROM tbl_book_copies WHERE book_id = @id", conn);
                        delCopies.Parameters.AddWithValue("@id", bookId);
                        delCopies.ExecuteNonQuery();

                        //Deletethebookitself
                        MySqlCommand delBook = new MySqlCommand(
                            "DELETE FROM tbl_books WHERE book_id = @id", conn);
                        delBook.Parameters.AddWithValue("@id", bookId);
                        delBook.ExecuteNonQuery();

                        MessageBox.Show("Book and all its copies have been deleted successfully.",
                            "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting book: " + ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            LoadBook();
            }
    }
}
