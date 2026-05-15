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

namespace School_Management_System
{
    public partial class Student : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=.;Initial Catalog=SchoolDB;Integrated Security=True");
        public Student()
        {
            InitializeComponent();
            ShowData();
        }
        void ShowData()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from Students", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("insert into Students values(@n,@r,@c,@p,@a)", con);

            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@r", txtRoll.Text);
            cmd.Parameters.AddWithValue("@c", txtClass.Text);
            cmd.Parameters.AddWithValue("@p", txtPhone.Text);
            cmd.Parameters.AddWithValue("@a", txtAddress.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Saved");
            ShowData();
        

    }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("delete from Students where Roll=@r", con);
            cmd.Parameters.AddWithValue("@r", txtRoll.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted");
            ShowData();
        }

        private void Student_Load(object sender, EventArgs e)
        {

        }
    }
}
