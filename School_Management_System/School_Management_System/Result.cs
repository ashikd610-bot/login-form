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
    public partial class Result : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=.;Initial Catalog=SchoolDB;Integrated Security=True");
        public Result()
        {
            InitializeComponent();
        }

        private void txtStudent_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Result_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int b = Convert.ToInt32(txtBangla.Text);
            int e1 = Convert.ToInt32(txtEnglish.Text);
            int m = Convert.ToInt32(txtMath.Text);

            double avg = (b + e1 + m) / 3.0;
            double gpa = avg / 20;

            txtGPA.Text = gpa.ToString("0.00");

            SqlCommand cmd = new SqlCommand("insert into Results values(@s,@b,@e,@m,@g)", con);

            cmd.Parameters.AddWithValue("@s", txtStudent.Text);
            cmd.Parameters.AddWithValue("@b", b);
            cmd.Parameters.AddWithValue("@e", e1);
            cmd.Parameters.AddWithValue("@m", m);
            cmd.Parameters.AddWithValue("@g", txtGPA.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Result Saved");
        }
    }
}
