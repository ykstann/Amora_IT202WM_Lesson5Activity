using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Amora_IT202WM_Lesson5Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void True(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            double basicIncome = double.Parse(txtBasicRate.Text) * double.Parse(txtBasicHours.Text);
            double honorIncome = double.Parse(txtHonorRate.Text) * double.Parse(txtHonorHours.Text);
            double otherIncome = double.Parse(txtOtherRate.Text) * double.Parse(txtOtherHours.Text);

            txtBasicIncome.Text = basicIncome.ToString("F2");
            txtHonorIncome.Text = honorIncome.ToString("F2");
            txtOtherIncome.Text = otherIncome.ToString("F2");

            double grossIncome = basicIncome + honorIncome + otherIncome;
            txtGrossIncome.Text = grossIncome.ToString("F2");

            double philHealth = (grossIncome * 0.05) / 2;
            if (philHealth < 500) philHealth = 500;
            if (philHealth > 5000) philHealth = 5000;

            txtSSS.Text = ComputeSSS(grossIncome).ToString("F2");
            txtPhilHealth.Text = philHealth.ToString("F2");
            txtPagIBIG.Text = "200.00";
            txtIncomeTax.Text = ComputeIncomeTax(grossIncome).ToString("F2");

        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            double grossIncome = double.Parse(txtGrossIncome.Text);

            double totalDeductions = double.Parse(txtSSS.Text)
                                   + double.Parse(txtPhilHealth.Text)
                                   + double.Parse(txtPagIBIG.Text)
                                   + double.Parse(txtIncomeTax.Text)
                                   + double.Parse(txtSSSLoan.Text)
                                   + double.Parse(txtPagIBIGLoan.Text)
                                   + double.Parse(txtFacultyDeposit.Text)
                                   + double.Parse(txtFacultyLoan.Text)
                                   + double.Parse(txtSalaryLoan.Text)
                                   + double.Parse(txtOtherLoans.Text);

            txtTotalDeductions.Text = totalDeductions.ToString("F2");
            txtNetIncome.Text = (grossIncome - totalDeductions).ToString("F2");

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox) ((TextBox)c).Clear();
            }
            txtPagIBIG.Text = "200.00";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Record saved!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Record updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private double ComputeSSS(double gross)
        {
            if (gross <= 3249.99) return 135.00;
            else if (gross <= 4249.99) return 180.00;
            else if (gross <= 5249.99) return 225.00;
            else if (gross <= 6249.99) return 270.00;
            else if (gross <= 7249.99) return 315.00;
            else if (gross <= 8249.99) return 360.00;
            else if (gross <= 9249.99) return 405.00;
            else if (gross <= 10249.99) return 450.00;
            else if (gross <= 12249.99) return 540.00;
            else if (gross <= 14249.99) return 630.00;
            else if (gross <= 16249.99) return 720.00;
            else if (gross <= 18249.99) return 810.00;
            else if (gross <= 20249.99) return 900.00;
            else return 1350.00;
        }

        private double ComputeIncomeTax(double gross)
        {
            double annual = gross * 12;

            if (annual <= 250000) return 0;
            else if (annual <= 400000) return ((annual - 250000) * 0.15) / 12;
            else if (annual <= 800000) return (22500 + (annual - 400000) * 0.20) / 12;
            else if (annual <= 2000000) return (102500 + (annual - 800000) * 0.25) / 12;
            else return (402500 + (annual - 2000000) * 0.30) / 12;
        }
    }
}
