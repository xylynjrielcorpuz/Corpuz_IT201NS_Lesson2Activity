using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Corpuz_IT201NS_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblStudentName_Click(object sender, EventArgs e)
        {

        }

        private void lblPrograms_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            //(Convert.ToInt32(txtUnitLecture.Text) + Convert.ToInt32(txtUnitLab.Text)).ToString();

            double LabFee, Cisco, Exam;

            lstNumber.Items.Add(txtCourseNumber.Text);
            lstCourseCode.Items.Add(txtCourseCode.Text);
            lstCourseDesc.Items.Add(txtCourseDesc.Text);
            lstUnitLec.Items.Add(txtUnitLecture.Text);
            lstUnitLab.Items.Add(txtUnitLab.Text);
            lstCreditUnits.Items.Add(txtCreditUnits.Text);
            lstTime.Items.Add(txtTime.Text);
            lstDay.Items.Add(txtDay.Text);

            txtTotalTuitionResult.Text = txtTotalTuitionFee.Text;
            txtTotalMiscFeeResult.Text = txtTotalMiscFee.Text;
            txtLaboratoryFeeResult.Text = txtLaboratoryFee.Text;
            txtCiscoLabFeeResult.Text = txtCiscoLabFee.Text;
            txtExamBookletFeeResult.Text = txtExamBookletFee.Text;

            double.TryParse(txtLaboratoryFee.Text, out LabFee);
            double.TryParse(txtCiscoLabFee.Text, out Cisco);
            double.TryParse(txtExamBookletFee.Text, out Exam);
            txtTotalOtherSchoolFees.Text = (LabFee+Cisco+Exam).ToString();

            txtTotalUnitsResult.Text = txtTotalUnits.Text;
            txtTotalTuitionAndFeeResult.Text = txtTotalTuitionAndFee.Text;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtTotalTuitionResult.Enabled = false;
            txtTotalMiscFeeResult.Enabled = false;

            txtLaboratoryFeeResult.Enabled = false;
            txtCiscoLabFeeResult.Enabled = false;
            txtExamBookletFeeResult.Enabled = false;
            txtTotalOtherSchoolFees.Enabled = false;

            txtTotalUnitsResult.Enabled = false;
            txtTotalTuitionAndFeeResult.Enabled = false;
        }

        private void lblNumberLst_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dtpDateEnrolled_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtScholar_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNewCancel_Click(object sender, EventArgs e)
        {
            // Clear all data entered in the textboxes
            txtStudentName.Clear();
            cboPrograms.SelectedIndex = -1;
            txtStudentNo.Clear();
            txtYearLevel.Clear();
            dtpDateEnrolled.Value = DateTime.Now;
            txtScholar.Clear();

            txtCourseNumber.Clear();
            txtCourseCode.Clear();
            txtCourseDesc.Clear();
            txtUnitLecture.Clear();
            txtUnitLab.Clear();
            txtTime.Clear();
            txtDay.Clear();

            txtCreditUnits.Clear();
            txtTotalUnits.Clear();
            txtLaboratoryFee.Clear();
            txtTotalTuitionFee.Clear();
            txtTotalMiscFee.Clear();
            txtCiscoLabFee.Clear();
            txtExamBookletFee.Clear();
            txtTotalTuitionAndFee.Clear();

            pbPicture.Image = null;

            txtCourseNumber.Focus();



        }

        private void cboPrograms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog pb = new OpenFileDialog();
            pb.Title = "Select an Image";
            pb.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (pb.ShowDialog() == DialogResult.OK)
            {
                pbPicture.Image = Image.FromFile(pb.FileName);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
