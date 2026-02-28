using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Almero_IT201NS_Lesson2Activity
{
    public partial class LessonActivity : Form
    {
        public LessonActivity()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void cboxProg_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboxProg.Items.Add("BS Information Technology");
            cboxProg.Items.Add("BS Computer Science");
            cboxProg.Items.Add("BS Library Information Science");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            TotalUnits.Text = txtUnit.Text;
            TotalTuition.Text = txtTuition.Text;
            TotalMisc.Text = txtMisc.Text;
            CompLab.Text = txtLabFee.Text;
            CiscoFee.Text = txtCisco.Text;
            ExamBooklet.Text = txtExam.Text;
            TotalOther.Text = txtTotal.Text;
            textBox8.Text = txtCredit.Text;
            MessageBox.Show("Data Submitted Successfully!");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtNumber.Text = "";
            txtYear.Text = "";
            txtScholar.Text = "";

            txtCourse.Text = "";
            txtCode.Text = "";
            txtDesc.Text = "";
            txtLec.Text = "";
            txtLab.Text = "";
            txtTime.Text = "";
            txtDay.Text = "";

            txtCredit.Text = "";
            txtUnit.Text = "";
            txtLabFee.Text = "";
            txtTuition.Text = "";
            txtMisc.Text = "";
            txtCisco.Text = "";
            txtExam.Text = "";
            txtTotal.Text = "";

            TotalTuition.Text = "";
            TotalMisc.Text = "";
            CompLab.Text = "";
            CiscoFee.Text = "";
            ExamBooklet.Text = "";
            TotalOther.Text = "";
            TotalUnits.Text = "";
            textBox8.Text = "";

            cboxProg.SelectedIndex = -1;
            pictureBox1.Image = null;

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            if (open.ShowDialog() == DialogResult.OK) ;
            pictureBox1.Image = Image.FromFile(open.FileName);
        }
    }
}
