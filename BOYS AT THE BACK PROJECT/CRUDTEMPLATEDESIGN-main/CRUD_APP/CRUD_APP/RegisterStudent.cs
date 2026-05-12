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
            cmbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmbSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string first_name = txtFirstName.Text;
            string last_name = txtLastName.Text;
            string course = cmbCourse.SelectedItem.ToString();
            string section = cmbSection.SelectedItem.ToString();
            int age; 
           
             //Validate input age
             if (string.IsNullOrEmpty(first_name) || string.IsNullOrEmpty(last_name) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields.");
            }
            //Validate input age
            if (int.TryParse(txtAge.Text.Trim(), out age))
            {
                
            }
            //Call db connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                //Create query to insert record to the database
                string query = "INSERT INTO students (first_name, last_name, course, section, age)" +
                    "VALUES (@first_name, @last_name, @course, @section, @age)";
                //Create MYSQL command
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@first_name", first_name);
                cmd.Parameters.AddWithValue("@last_name", last_name);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);
                //Execute the command
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student registered successfully");
                //Clear fields after save
                txtFirstName.Clear();
                txtLastName.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;
                txtAge.Clear();

            }
            catch (Exception ex)
            {
                //Show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            {
                //Close Databasse Connection
                db.Close();
            }
        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
