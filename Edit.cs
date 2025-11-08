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
    public partial class Edit : Form
    {
        private int bookId;
        public Edit(int id, string title, string author, string genre, int year)
        {
            InitializeComponent();
            bookId = id;
            txtTitle.Text = title;
            txtAuthor.Text = author;
            txtGenre.Text = genre;
            txtYear.Text = year.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connector.connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("UPDATE tbl_books SET title=@title, author=@author, genre=@genre, publication_year=@year WHERE book_id=@id", conn);
                cmd.Parameters.AddWithValue("@id", bookId);
                cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@author", txtAuthor.Text.Trim());
                cmd.Parameters.AddWithValue("@genre", txtGenre.Text.Trim());
                cmd.Parameters.AddWithValue("@year", txtYear.Text.Trim());
                cmd.ExecuteNonQuery();

                MessageBox.Show("Book updated successfully!");
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
