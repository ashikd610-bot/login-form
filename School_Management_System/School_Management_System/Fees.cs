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
    public partial class Fees : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=.;Initial Catalog=SchoolDB;Integrated Security=True");
        public Fees()
        {
            InitializeComponent();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("insert into Fees values(@s,@m,@a)", con);

            cmd.Parameters.AddWithValue("@s", txtStudent.Text);
            cmd.Parameters.AddWithValue("@m", txtMonth.Text);
            cmd.Parameters.AddWithValue("@a", txtAmount.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Fees Paid");
        }
    }
}
