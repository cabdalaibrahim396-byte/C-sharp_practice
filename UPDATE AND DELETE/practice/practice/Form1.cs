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

namespace practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connStr = "data source=DESKTOP-86J55PM\\SQLEXPRESS; initial catalog=University; Integrated Security=True";

        

        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {

                SqlConnection cnn = new SqlConnection(connStr);


                string query = "select *from Students";


                SqlDataAdapter da = new SqlDataAdapter(query, cnn);


                DataTable dt = new DataTable();


                da.Fill(dt);

                dataGridView1.DataSource = dt;

            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
                    }

      
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btninseert_Click(object sender, EventArgs e)
        {
            try
            {
                ////create query-insert
                 SqlConnection cnn = new SqlConnection(connStr);

                string quary = "insert into Students values (@ID  , @FullName, @Age ,@Mobile)";

             cnn.Open();

                SqlCommand cmd = new SqlCommand(quary, cnn);

                ////REDING AND SAVE
                cmd.Parameters.AddWithValue("@ID", txtid.Text);
                cmd.Parameters.AddWithValue("@FullName", txtname.Text);
                cmd.Parameters.AddWithValue("@Age", txtage.Text);
                cmd.Parameters.AddWithValue("@Mobile", txtmobile.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("waa la xareyey ");

                cnn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void btnupdate_Click(object sender, EventArgs e)
        {



            try
            {
                SqlConnection cnn = new SqlConnection(connStr);

                string query = "UPDATE Students SET FullName=@FullName, Age=@Age, Mobile=@Mobile WHERE ID=@ID";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ID", txtid.Text);
                cmd.Parameters.AddWithValue("@FullName", txtname.Text);
                cmd.Parameters.AddWithValue("@Age", txtage.Text);
                cmd.Parameters.AddWithValue("@Mobile", txtmobile.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Waa la update gareeyay");

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void brndelete_Click(object sender, EventArgs e)
        {

            try
            {
                SqlConnection cnn = new SqlConnection(connStr);

                string query = "DELETE FROM Students WHERE ID=@ID";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ID", txtid.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Waa la tirtiray");

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}


