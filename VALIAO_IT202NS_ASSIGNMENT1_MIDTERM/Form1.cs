using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VALIAO_IT202NS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbDepartment.Items.Add("College of Engineering and Architecture");
            cmbDepartment.Items.Add("College of Information Technology and Computer Studies");
            cmbDepartment.Items.Add("College of Business Administration");
            cmbDepartment.Items.Add("College of Fine Arts and Design");
            cmbDepartment.Items.Add("College of Liberal Arts and Education");

            cmbCourse.Items.Add("BS Information Technology");
            cmbCourse.Items.Add("BS Computer Science");
            cmbCourse.Items.Add("BS Information Systems");
            cmbCourse.Items.Add("BS Civil Engineering");
            cmbCourse.Items.Add("BS Mechanical Engineering");
            cmbCourse.Items.Add("BS Aeronotical Engineering");
            cmbCourse.Items.Add("BS Architecture");
            cmbCourse.Items.Add("BS Business Administration");

            cmbSection.Items.Add("1A");
            cmbSection.Items.Add("1B");
            cmbSection.Items.Add("1C");
            cmbSection.Items.Add("2A");
            cmbSection.Items.Add("2B");
            cmbSection.Items.Add("2C");
            cmbSection.Items.Add("3A");
            cmbSection.Items.Add("3B");
            cmbSection.Items.Add("4A");
            cmbSection.Items.Add("4B");

            cmbDepartment.SelectedIndex = 0;
            cmbCourse.SelectedIndex = 0;
            cmbSection.SelectedIndex = 0;
        }
        private double GetPercentage(TextBox scoreBox, TextBox totalBox)
        {
            try
            {
                double score = double.Parse(scoreBox.Text);
                double total = double.Parse(totalBox.Text);

                // VALIDATION
                if (total == 0)
                    throw new DivideByZeroException();

                if (score > total)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return 0;
                }

                if (score < 0 || total < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return 0;
                }

                return (score / total) * 60 + 40;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
                return 0;
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
                return 0;
            }
        }
        private double ComputeAverage(double[] values)
        {
            double sum = 0;

            for (int i = 0; i < values.Length; i++)
            {
                sum += values[i];
            }

            return sum / values.Length;
        }
        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                // ================= PRELIM =================
                double[] prelimClassPerf = {
                    GetPercentage(txtPSA1, txtPTA1),
                    GetPercentage(txtPSA2, txtPTA2),
                    GetPercentage(txtPSS1, txtPTS1),
                    GetPercentage(txtPSS2, txtPTS2),
                    GetPercentage(txtPSR1, txtPTR1),
                    GetPercentage(txtPSR2, txtPTR2)
                };

                double[] prelimLab = {
                    GetPercentage(txtPSL1, txtPTL1),
                    GetPercentage(txtPSL2, txtPTL2),
                    GetPercentage(txtPSL3, txtPTL3),
                    GetPercentage(txtPSL4, txtPTL4)
                };

                double[] prelimQuiz = {
                    GetPercentage(txtPSQ1, txtPTQ1),
                    GetPercentage(txtPSQ2, txtPTQ2),
                    GetPercentage(txtPSQ3, txtPTQ3)
                };

                double[] prelimLabExam = {
                    GetPercentage(txtPSLE1, txtPTLE1),
                    GetPercentage(txtPSLE2, txtPTLE2)
                };

                double prelimWritten = GetPercentage(txtPSWE, txtPTWE);

                double prelim =
                    (ComputeAverage(prelimClassPerf) * 0.10) +
                    (ComputeAverage(prelimLab) * 0.10) +
                    (ComputeAverage(prelimQuiz) * 0.20) +
                    (ComputeAverage(prelimLabExam) * 0.20) +
                    (prelimWritten * 0.40);

                txtPrelimResult.Text = prelim.ToString("F2");

                // ================= MIDTERM =================
                double[] midClassPerf = {
                    GetPercentage(txtMSA1, txtMTA1),
                    GetPercentage(txtMSA2, txtMTA2),
                    GetPercentage(txtMSS1, txtMTS1),
                    GetPercentage(txtMSS2, txtMTS2),
                    GetPercentage(txtMSR1, txtMTR1),
                    GetPercentage(txtMSR2, txtMTR2)
                };

                double[] midLab = {
                    GetPercentage(txtMSL1, txtMTL1),
                    GetPercentage(txtMSL2, txtMTL2),
                    GetPercentage(txtMSL3, txtMTL3),
                    GetPercentage(txtMSL4, txtMTL4)
                };

                double[] midQuiz = {
                    GetPercentage(txtMSQ1, txtMTQ1),
                    GetPercentage(txtMSQ2, txtMTQ2),
                    GetPercentage(txtMSQ3, txtMTQ3)
                };

                double[] midLabExam = {
                    GetPercentage(txtMSLE1, txtMTLE1),
                    GetPercentage(txtMSLE2, txtMTLE2)
                };

                double midWritten = GetPercentage(txtMSWE, txtMTWE);

                double midterm =
                    (ComputeAverage(midClassPerf) * 0.10) +
                    (ComputeAverage(midLab) * 0.10) +
                    (ComputeAverage(midQuiz) * 0.20) +
                    (ComputeAverage(midLabExam) * 0.20) +
                    (midWritten * 0.40);

                txtMidtermResult.Text = midterm.ToString("F2");

                // ================= FINALS =================
                double[] finClassPerf = {
                    GetPercentage(txtFSA1, txtFTA1),
                    GetPercentage(txtFSA2, txtFTA2),
                    GetPercentage(txtFSS1, txtFTS1),
                    GetPercentage(txtFSS2, txtFTS2),
                    GetPercentage(txtFSR1, txtFTR1),
                    GetPercentage(txtFSR2, txtFTR2)
                };

                double[] finLab = {
                    GetPercentage(txtFSL1, txtFTL1),
                    GetPercentage(txtFSL2, txtFTL2),
                    GetPercentage(txtFSL3, txtFTL3),
                    GetPercentage(txtFSL4, txtFTL4)
                };

                double[] finQuiz = {
                    GetPercentage(txtFSQ1, txtFTQ1),
                    GetPercentage(txtFSQ2, txtFTQ2),
                    GetPercentage(txtFSQ3, txtFTQ3)
                };

                double finalProject =
                    (GetPercentage(txtFSP, txtFTP) +
                     GetPercentage(txtFSM, txtFTM)) / 2;

                double finalWritten = GetPercentage(txtFSWE, txtFTWE);

                double finals =
                    (ComputeAverage(finClassPerf) * 0.05) +
                    (ComputeAverage(finLab) * 0.10) +
                    (ComputeAverage(finQuiz) * 0.20) +
                    (finalProject * 0.25) +
                    (finalWritten * 0.40);

                txtFinalsResult.Text = finals.ToString("F2");

                // ================= FINAL GRADE =================
                double finalGrade =
                    (prelim * 0.33) +
                    (midterm * 0.33) +
                    (finals * 0.33);

                txtFinalGrade.Text = finalGrade.ToString("F2");

                // ================= STUDENT INFO =================
                txtNameResult.Text =
                    txtFirstName.Text + " " +
                    txtMiddleName.Text + " " +
                    txtLastName.Text;

                txtIDResult.Text = txtStudentID.Text;
                txtDepartmentResult.Text = cmbDepartment.Text;
                txtCourseResult.Text = cmbCourse.Text;
                txtSectionResult.Text = cmbSection.Text;
                txtSubjectResult.Text = txtSubject.Text;
                txtInstructorResult.Text = txtInstructor.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void btnClear1_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }

                if (c is ComboBox)
                {
                    ((ComboBox)c).SelectedIndex = -1;
                }
            }
        }
        private void btnClear2_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text == "" ||
                txtLastName.Text == "" ||
                txtStudentID.Text == "" ||
                cmbDepartment.SelectedIndex == -1 ||
                cmbCourse.SelectedIndex == -1 ||
                cmbSection.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all student information.");
                return;
            }

            // UPDATE RESULT SECTION
            txtNameResult.Text =
                txtFirstName.Text + " " +
                txtMiddleName.Text + " " +
                txtLastName.Text;

                txtIDResult.Text = txtStudentID.Text;
                txtDepartmentResult.Text = cmbDepartment.Text;
                txtCourseResult.Text = cmbCourse.Text;
                txtSectionResult.Text = cmbSection.Text;
                txtSubjectResult.Text = txtSubject.Text;
                txtInstructorResult.Text = txtInstructor.Text;

            MessageBox.Show("Student information updated successfully!");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // VALIDATION
            if (txtFirstName.Text == "" ||
                txtLastName.Text == "" ||
                txtStudentID.Text == "" ||
                cmbDepartment.SelectedIndex == -1 ||
                cmbCourse.SelectedIndex == -1 ||
                cmbSection.SelectedIndex == -1 ||
                txtSubject.Text == "" ||
                txtInstructor.Text == "")
            {
                MessageBox.Show("Please complete all student information before saving.",
                                "Incomplete Data",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            // CONFIRMATION
            DialogResult result = MessageBox.Show(
                "Do you want to save this student information?",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Student information saved successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void groupBox16_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox12_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }
    }
}
