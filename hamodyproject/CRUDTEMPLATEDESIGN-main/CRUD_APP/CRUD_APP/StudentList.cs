using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CRUD_APP
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }
        //costum fuction/capsule
        private void LoadStudents()
        {
          string searchValue = txtSearch.Text.Trim();
          
          DBConnect db =new DBConnect();

            try 
            {
              db.Open();
                string query = "SELECT * FROM tblstudentlist ";
                query += "WHERE firstname LIKE @searchValue or lastname LIKE @searchValue";

                MySql.Data.MySqlClient.MySqlCommand cmb =
                new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmb.Parameters.AddWithValue("@searchValue","%" + searchValue + "%");
                // getting the data value "table"
                MySql.Data.MySqlClient.MySqlDataAdapter adapter =
                    new MySql.Data.MySqlClient.MySqlDataAdapter(cmb);
                //storing data to variable "table"
                System.Data.DataTable table = new System.Data.DataTable();

                adapter.Fill(table);

                dgvStudents.DataSource = table;


            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                db.Close();
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //DELETE BUTTON
          

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }
    }
}
