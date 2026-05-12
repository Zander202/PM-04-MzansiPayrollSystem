using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MzansiPayrollSystem
{
    public partial class Form1 : Form
    {
        private PayrollCalculator calculator = new PayrollCalculator();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double hours;
            int dependents;

            // VALIDATION
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter contractor name");
                return;
            }

            if (!double.TryParse(txtHours.Text, out hours))
            {
                MessageBox.Show("Hours worked must be numeric");
                return;
            }

            if (!int.TryParse(txtDependents.Text, out dependents))
            {
                MessageBox.Show("Dependents must be numeric");
                return;
            }

            if (hours < 0)
            {
                MessageBox.Show("Hours worked cannot be negative");
                return;
            }

            if (dependents < 0)
            {
                MessageBox.Show("Dependents cannot be negative");
                return;
            }

            if (dependents > 10)
            {
                MessageBox.Show("Dependents cannot exceed 10");
                return;
            }

            // CALCULATIONS using PayrollCalculator class
            double grossPay = calculator.CalculateGrossPay(hours);
            double uif = calculator.CalculateUIF(grossPay);
            double membershipFee = calculator.CalculateMembershipFee(grossPay);
            double paye = calculator.CalculatePAYE(grossPay, dependents);
            double netPay = calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);
            double totalDeductions = uif + membershipFee + paye;

            // OUTPUT
            txtGross.Text = grossPay.ToString("C");
            txtUIF.Text = uif.ToString("C");
            txtMembership.Text = membershipFee.ToString("C");
            txtPAYE.Text = paye.ToString("C");
            txtTotalDeduction.Text = totalDeductions.ToString("C");
            txtNetPay.Text = netPay.ToString("C");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();
            txtGross.Clear();
            txtUIF.Clear();
            txtPAYE.Clear();
            txtMembership.Clear();
            txtTotalDeduction.Clear();
            txtNetPay.Clear();
            txtName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}