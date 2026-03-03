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
            program_comboBox.Items.Add("BS Information Technology");
            program_comboBox.Items.Add("BS Computer Engineering");
            program_comboBox.Items.Add("BS Electrical Engineering");
            program_comboBox.Items.Add("BS Computer Science");
            program_comboBox.Items.Add("BS Mechanical Engineering");
            program_comboBox.Items.Add("BS Industrial Engineering");

            year_level_comboBox.Items.Add("1st Year");
            year_level_comboBox.Items.Add("2nd Year");
            year_level_comboBox.Items.Add("3rd Year");
            year_level_comboBox.Items.Add("4th Year");

            scholar_comboBox.Items.Add("Academic Scholar");
            scholar_comboBox.Items.Add("Athletic Scholar");
            scholar_comboBox.Items.Add("Cultural Scholar");
            scholar_comboBox.Items.Add("None");

            mode_comboBox.Items.Add("Online");
            mode_comboBox.Items.Add("On-Site");

            scheduleOfCourses.RowCount = 7;
        }

        private void exit_button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clear_student_information_Click(object sender, EventArgs e)
        {
            studentName.Text = "";
            studentNumber.Text = "";

            program_comboBox.SelectedIndex = -1;
            year_level_comboBox.SelectedIndex = -1;
            scholar_comboBox.SelectedIndex = -1;
            mode_comboBox.SelectedIndex = -1;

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
            scheduleOfCourses.RowCount = 0;
            scheduleOfCourses.RowCount = 7;

            clear_schedule_courses.Enabled = false;
        }

        private void scheduleOfCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void compute_fees_button_Click(object sender, EventArgs e)
        {
            double lectureRate = 1500.00;
            double labRate = 2500.00;
            double comLabFeeValue = 2500.00;
            double sapFeeValue = 2000.00;
            double ciscoLabFeeValue = 4500.00;
            double examBookletFeeValue = 450.00;
            double downpaymentValue = 8000.00;

            double totalCreditUnits = 0;
            double totalLecUnits = 0;
            double totalLabUnits = 0;

            foreach (DataGridViewRow row in scheduleOfCourses.Rows)
            {
                if (row.Cells[4].Value != null && row.Cells[5].Value != null)
                {
                    double lec = Convert.ToDouble(row.Cells[4].Value);
                    double lab = Convert.ToDouble(row.Cells[5].Value);

                    totalLecUnits += lec;
                    totalLabUnits += lab;

                    double rowCredits = lec + lab;
                    row.Cells[6].Value = rowCredits;
                    totalCreditUnits += rowCredits;
                }
            }

            double tuitionFeeVal = totalLecUnits * lectureRate;
            double comLabFeeVal = totalLabUnits * comLabFeeValue;

            double calculatedComLabFee = totalLabUnits * labRate;

            double totalOtherFeesVal = calculatedComLabFee + sapFeeValue + ciscoLabFeeValue;

            double totalTuitionAndFeesVal = tuitionFeeVal + totalOtherFeesVal;
            double remainingBalance = totalTuitionAndFeesVal - downpaymentValue;
            double installmentAmount = remainingBalance / 3;

            totalTuitionFee.Text = tuitionFeeVal.ToString("N2");
            comLabFee.Text = calculatedComLabFee.ToString("N2");
            sapFee.Text = sapFeeValue.ToString("N2");
            ciscoLabFee.Text = ciscoLabFeeValue.ToString("N2");
            examBookletFee.Text = examBookletFeeValue.ToString("N2");
            totalOtherFee.Text = totalOtherFeesVal.ToString("N2");
            miscFees.Text = totalOtherFeesVal.ToString("N2");

            totalTuitionAndFees.Text = totalTuitionAndFeesVal.ToString("N2");
            downpayment.Text = downpaymentValue.ToString("N2");
            firstInstallment.Text = installmentAmount.ToString("N2");
            secondInstallment.Text = installmentAmount.ToString("N2");
            thirdInstallment.Text = installmentAmount.ToString("N2");

            grandTotal.Text = totalTuitionAndFeesVal.ToString("N2");
        }

        private void totalCreditUnits_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void totalTuitionFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void miscFees_TextChanged(object sender, EventArgs e)
        {

        }

        private void comLabFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void sapFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void ciscoLabFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void examBookletFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void totalOtherFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void totalTuitionAndFees_TextChanged(object sender, EventArgs e)
        {

        }

        private void modeOfPayment_TextChanged(object sender, EventArgs e)
        {

        }

        private void installmentCharge_TextChanged(object sender, EventArgs e)
        {

        }

        private void downpayment_TextChanged(object sender, EventArgs e)
        {

        }

        private void firstInstallment_TextChanged(object sender, EventArgs e)
        {

        }

        private void secondInstallment_TextChanged(object sender, EventArgs e)
        {

        }

        private void thirdInstallment_TextChanged(object sender, EventArgs e)
        {

        }

        private void amountDues_TextChanged(object sender, EventArgs e)
        {

        }

        private void grandTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void discount_TextChanged(object sender, EventArgs e)
        {

        }
    }
}