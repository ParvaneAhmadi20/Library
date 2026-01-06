using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class BookForm : Form
    {
        string connectionString = "Data Source=.; Initial Catalog= Library; Integrated Security= True; " +
                                 "Encrypt=False";
        string insertquery =
    "INSERT INTO BookForm (Title, Authour, PublishYear, Genre, [Count]) " +
    "VALUES (@Title, @Authour, @PublishYear, @Genre, @Count)";

        int selectedBookId = -1;
        public BookForm()
        {
            InitializeComponent();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
            string.IsNullOrWhiteSpace(txtAuthour.Text) ||
            string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Please fill in all required fields",
                    "Invalid Year",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            if (nudCount.Value <= 0)
            {
                MessageBox.Show("Please enter a correct count",
                    "Invalid Count",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show(
                       "Do you want to save your data?",
                       "Save Confirmation",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question);
            if (result == DialogResult.No)
                return;
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand CommandInsert = new SqlCommand(insertquery, connection))

                    {
                        CommandInsert.Parameters.AddWithValue("@Title", txtTitle.Text);
                        CommandInsert.Parameters.AddWithValue("@Authour", txtAuthour.Text);
                        CommandInsert.Parameters.AddWithValue("@PublishYear", int.Parse(txtPublished.Text));
                        CommandInsert.Parameters.AddWithValue("@Genre", txtGenre.Text);
                        CommandInsert.Parameters.AddWithValue("@Count", (int)nudCount.Value);
                        connection.Open();
                        CommandInsert.ExecuteNonQuery();
                    }
                    {
                        txtTitle.Text = "";
                        txtAuthour.Text = "";
                        txtPublished.Text = "";
                        txtGenre.Text = "";
                        nudCount.Text = "";
                        LoadBooks();
                        MessageBox.Show(
                            "Book added successfully",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("PublishedYear must be a number",
                        "Caution",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }
        private void LoadBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("Select * from BookForm", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dvgBookForm.DataSource = dt;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookId == -1)
            {
                MessageBox.Show("Select a row for delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
              DialogResult Result= MessageBox.Show("Are you sure Delete this row?", "Question",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (Result == DialogResult.Yes)
            {
                 using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string quary = "Delete from BookForm where ID= @Id";
                    SqlCommand cmd = new SqlCommand(quary, con);
                    cmd.Parameters.AddWithValue("@Id", selectedBookId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your book deleted.", "Delete Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBooks();
                }
            }
            
        }

        private void dvgBookForm_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgBookForm.Rows[e.RowIndex];
                selectedBookId= Convert.ToInt32(row.Cells["Id"].Value);
                txtTitle.Text= row.Cells["Title"].Value.ToString(); 
                txtAuthour.Text= row.Cells["Authour"].Value.ToString();
                txtPublished.Text= row.Cells["PublishYear"].Value.ToString();
                txtGenre.Text= row.Cells["Genre"].Value.ToString() ;
                nudCount.Value= Convert.ToInt32(row.Cells["Count"].Value);
            }
        }
    }
}
