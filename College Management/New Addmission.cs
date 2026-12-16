using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace College_Management
{
    public partial class New_Addmission : Form
    {
        public New_Addmission()
        {
            InitializeComponent();
        }

        private void New_Addmission_Load(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            String name = txtFullName.Text;
            String mname = txtMotherName.Text;
            String gender = "";

            bool isChecked = radioButtonMale.Checked;

            if (isChecked)
            {
                gender = radioButtonMale.Text;
            }
            else
            {
                gender = radioButtonFemale.Text;
            }

            String dob = dateTimePickerDOB.Text;
            Int64 mobile = Int64.Parse(txtMobile.Text);
            String email = txtEmail.Text;
            String semester = txtSemester.Text;
            String program = txtProgramming.Text;
            String sname = txtSchoolName.Text;
            String duration = txtDuration.Text;
            String add = txtAddress.Text;

            SqlConnection con = new SqlConnection(
"Server=EXAMSEC;Database=college;Integrated Security=True;TrustServerCertificate=True");

            SqlCommand cmd = new SqlCommand
            {
                Connection = con
            };

            cmd.CommandText = "insert into NewAdmission (fname,mname,gender,dob,mobile,email,semester,prog,sname,duration,addres) values ('"
    + name + "','"
    + mname + "','"
    + gender + "','"
    + dob + "',"
    + mobile + ",'"
    + email + "','"
    + semester + "','"
    + program + "','"
    + sname + "','"
    + duration + "','"
    + add + "')";
            SqlDataAdapter DA = new SqlDataAdapter(cmd);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            con.Close();
            MessageBox.Show("Data Saved. Remember the Registration ID",
    "Data", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        }

        private void New_Addmission_Load_1(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
"Server=EXAMSEC;Database=college;Integrated Security=True;TrustServerCertificate=True");

            SqlCommand cmd = new SqlCommand
            {
                Connection = con
            };

            cmd.CommandText = "Select max(NAID) from NewAdmission";
            SqlDataAdapter DA = new SqlDataAdapter(cmd);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            
            Int64 abc=Convert.ToInt64(DS.Tables[0].Rows[0][0]);
            label13.Text = (abc + 1).ToString();
        }
    }
}
