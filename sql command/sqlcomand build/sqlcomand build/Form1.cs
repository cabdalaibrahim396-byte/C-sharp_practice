using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sqlcomand_build
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-86J55PM\SQLEXPRESS;Initial Catalog=shopee;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");
        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                // Table in memory
                DataTable dt = new DataTable();

                // Adapter runs the SELECT on the Shop table
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

                // Builder creates the INSERT command automatically
                SqlCommandBuilder cb = new SqlCommandBuilder(da);

                // Load the table and its columns
                da.Fill(dt);

                // Create a new empty row
                DataRow row = dt.NewRow();

                // Do NOT set ItemId, the database creates it (IDENTITY)
                row["ItemName"] = txtname.Text;   // item name
                row["Price"] = txtprice.Text;      // price
                row["Quantity"] = txtuantity.Text;   // quantity

                // Add the row to the table (memory only)
                dt.Rows.Add(row);

                // Send the INSERT to the database
                da.Update(dt);

                // Reload the table so the new ItemId appears
                dt.Clear();
                da.Fill(dt);

                // Show the table in the grid
                dataGridView1.DataSource = dt;

                // Tell the user
                MessageBox.Show("Item Added Successfully");
            }
            // catch: runs only if an error happened inside try
            catch (Exception ex)
            {
                // Show the error message
                MessageBox.Show(ex.Message);
            }
        }

        private void btnread_Click(object sender, EventArgs e)
        {
            // try: run the code; if an error happens, jump to catch
            try
            {
                // Table in memory
                DataTable dt = new DataTable();

                // Adapter runs the SELECT on the Shop table
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

                // Fill the table with data from the database
                da.Fill(dt);

                // Show the data in the grid
                dataGridView1.DataSource = dt;
            }
            // catch: runs only if an error happened inside try
            catch (Exception ex)
            {
                // Show the error message
                MessageBox.Show(ex.Message);
            }
        }

        private void lblupdate_Click(object sender, EventArgs e)
        {
            // try: run the code; if an error happens, jump to catch
            try
            {
                // Table in memory
                DataTable dt = new DataTable();

                // Adapter runs the SELECT on the Shop table
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

                // Builder creates the UPDATE command automatically
                SqlCommandBuilder cb = new SqlCommandBuilder(da);

                // Load the primary key so Find() works
                da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                // Fill the table with data from the database
                da.Fill(dt);

                // Find the item whose ItemId matches the textbox
                DataRow row = dt.Rows.Find(int.Parse(txtid.Text));

                // If the item exists
                if (row != null)
                {
                    // Change the item name (from the textbox)
                    row["ItemName"] = txtname.Text;

                    // Change the price (from the textbox)
                    row["Price"] = txtprice.Text;

                    // Change the quantity (from the textbox)
                    row["Quantity"] =txtuantity .Text;

                    // Send the UPDATE to the database
                    da.Update(dt);

                    // Show the updated table in the grid
                    dataGridView1.DataSource = dt;

                    // Tell the user
                    MessageBox.Show("Updated Successfully");
                }
                // If no item has this Id
                else
                {
                    // Tell the user
                    MessageBox.Show("Item Not Found");
                }
            }
            // catch: runs only if an error happened inside try
            catch (Exception ex)
            {
                // Show the error message
                MessageBox.Show(ex.Message);
            }
        }

        private void lbldelate_Click(object sender, EventArgs e)
        {
            // try: run the code; if an error happens, jump to catch
            try
            {
                // Table in memory
                DataTable dt = new DataTable();

                // Adapter runs the SELECT on the Shop table
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

                // Builder creates the DELETE command automatically
                SqlCommandBuilder cb = new SqlCommandBuilder(da);

                // Load the primary key so Find() works
                da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                // Fill the table with data from the database
                da.Fill(dt);

                // Find the item whose ItemId matches the textbox
                DataRow row = dt.Rows.Find(int.Parse(txtid.Text));

                // If the item exists
                if (row != null)
                {
                    // Mark the row as deleted (memory only)
                    row.Delete();

                    // Send the DELETE to the database
                    da.Update(dt);

                    // Show the updated table in the grid
                    dataGridView1.DataSource = dt;

                    // Tell the user
                    MessageBox.Show("Deleted Successfully");
                }
                // If no item has this Id
                else
                {
                    // Tell the user
                    MessageBox.Show("Item Not Found");
                }
            }
            // catch: runs only if an error happened inside try
            catch (Exception ex)
            {
                // Show the error message
                MessageBox.Show(ex.Message);
            }
        }
    }
}
