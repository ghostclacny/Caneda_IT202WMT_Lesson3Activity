using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caneda_IT202WMT_ActivityBook3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //College Program ComboBox Items
            program_comboBox.Items.Add("BS Information Technology");
            program_comboBox.Items.Add("BS Computer Engineering");
            program_comboBox.Items.Add("BS Electrical Engineering");
            program_comboBox.Items.Add("BS Computer Science");
            program_comboBox.Items.Add("BS Mechanical Engineering");
            program_comboBox.Items.Add("BS Industrial Engineering");

            //College Year Level ComboBox Items
            year_level_comboBox.Items.Add("1st Year");
            year_level_comboBox.Items.Add("2nd Year");
            year_level_comboBox.Items.Add("3rd Year");
            year_level_comboBox.Items.Add("4th Year");

            //Scholarship ComboBox Items
            scholar_comboBox.Items.Add("Academic Scholar");
            scholar_comboBox.Items.Add("Athletic Scholar");
            scholar_comboBox.Items.Add("Cultural Scholar");
            scholar_comboBox.Items.Add("None");

            //Mode of Learning ComboBox Items
            mode_comboBox.Items.Add("Online");
            mode_comboBox.Items.Add("On-Site");

            //DataGrid
            scheduleOfCourses.RowCount = 7;
        }

        private void exit_button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clear_student_information_Click(object sender, EventArgs e)
        {
            //Student Information Text Box Clearance
            studentName.Text = "";
            studentNumber.Text = "";

            //ComboBox Clearance
            program_comboBox.SelectedIndex = -1;
            year_level_comboBox.SelectedIndex = -1;
            scholar_comboBox.SelectedIndex = -1;
            mode_comboBox.SelectedIndex = -1;

            //Focus on Student Name Text Box
            studentName.Focus();
        }

        private void program_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void year_level_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void scholar_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void mode_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void clear_schedule_courses_Click(object sender, EventArgs e)
        {
            //Schedule Courses Text Box Clearance
            scheduleOfCourses.RowCount = 0;
            scheduleOfCourses.RowCount = 7;
        }

        private void scheduleOfCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void compute_fees_button_Click(object sender, EventArgs e)
        {
            double totalLectureUnits = 0;
            foreach (DataGridViewRow row in scheduleOfCourses.Rows)
            {
                if (row.Cells[4] == null) continue;
                {
                    totalLectureUnits += Convert.ToDouble(row.Cells[4].Value);
                }
            }
            double tuitionFee == totalLectureUnits * 1500;
            total_tuition = tuitionFee.ToString("N2");
        }

        private void totalCreditUnits_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
