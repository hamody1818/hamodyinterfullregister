using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void RegisterStudent_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM", "INTREP" });
            cmbSection.Items.AddRange(new string[] { "ACT-1F", "BSOA-1G", "HM-1Z", "INTREP-1A" });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text.Trim();
            string lastname = txtLastName.Text.Trim();
            string course = cmbCourse.SelectedItem?.ToString();
            string section = cmbSection.SelectedItem?.ToString();
            int age = 0;

            //validate
            if (string.IsNullOrEmpty(firstname))
            {
                MessageBox.Show("Please enter your firstname");
                return;//stop process
            }
            else if (string.IsNullOrEmpty(lastname))
            {
                MessageBox.Show("Please enter your lastname");
                return;
            }
            else if (string.IsNullOrEmpty(course))
            {
                MessageBox.Show("Please enter your course");
                return;
            }
            else if (string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please enter your section");
                return;
            }
            else if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please entr valid age");
                return;
            }
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO tblstudentlist ";
                query += "(firstname, lastname, course, section, age) ";
                query += "VALUES (@firstnameVal, @lastnameVal, @courseVal, @sectionVal, @ageVal)";


                MySql.Data.MySqlClient.MySqlCommand cmb =
                new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmb.Parameters.AddWithValue("@firstnameVal", firstname);
                cmb.Parameters.AddWithValue("@lastnameVal", lastname);
                cmb.Parameters.AddWithValue("@courseVal", course);
                cmb.Parameters.AddWithValue("@sectionVal", section);
                cmb.Parameters.AddWithValue("@ageVal", age);
                cmb.ExecuteNonQuery();
                MessageBox.Show("Register successfully");
                txtFirstName.Clear();
                txtLastName.Clear();
                cmbCourse.Text = "";
                cmbSection.Text = "";
                txtAge.Clear();
                
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Something went wrong");
                //optional
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                db.Close();
            }
        }
    }
}
