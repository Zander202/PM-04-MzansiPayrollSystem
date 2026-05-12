namespace MzansiPayrollSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();

            this.lblName = new System.Windows.Forms.Label();
            this.lblHours = new System.Windows.Forms.Label();
            this.lblDependents = new System.Windows.Forms.Label();

            this.lblGross = new System.Windows.Forms.Label();
            this.lblPAYE = new System.Windows.Forms.Label();
            this.lblUIF = new System.Windows.Forms.Label();
            this.lblMembership = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblNet = new System.Windows.Forms.Label();

            this.txtName = new System.Windows.Forms.TextBox();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.txtDependents = new System.Windows.Forms.TextBox();

            this.txtGross = new System.Windows.Forms.TextBox();
            this.txtPAYE = new System.Windows.Forms.TextBox();
            this.txtUIF = new System.Windows.Forms.TextBox();
            this.txtMembership = new System.Windows.Forms.TextBox();
            this.txtTotalDeduction = new System.Windows.Forms.TextBox();
            this.txtNetPay = new System.Windows.Forms.TextBox();

            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // FORM

            this.BackColor = System.Drawing.Color.DarkBlue;
            this.ClientSize = new System.Drawing.Size(720, 360);
            this.Text = "Mzansi Tech Contractors Payroll System";

            // TITLE

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(220, 30);
            this.lblTitle.Text = "Mzansi Tech Contractors";

            // LEFT LABELS

            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(60, 100);
            this.lblName.Text = "Contractor Name";

            this.lblHours.AutoSize = true;
            this.lblHours.ForeColor = System.Drawing.Color.White;
            this.lblHours.Location = new System.Drawing.Point(60, 140);
            this.lblHours.Text = "Hours Worked";

            this.lblDependents.AutoSize = true;
            this.lblDependents.ForeColor = System.Drawing.Color.White;
            this.lblDependents.Location = new System.Drawing.Point(30, 180);
            this.lblDependents.Text = "Number of Dependents";

            // INPUTS

            this.txtName.Location = new System.Drawing.Point(190, 100);
            this.txtName.Size = new System.Drawing.Size(120, 20);

            this.txtHours.Location = new System.Drawing.Point(190, 140);
            this.txtHours.Size = new System.Drawing.Size(120, 20);

            this.txtDependents.Location = new System.Drawing.Point(190, 180);
            this.txtDependents.Size = new System.Drawing.Size(120, 20);

            // RIGHT LABELS

            this.lblGross.AutoSize = true;
            this.lblGross.ForeColor = System.Drawing.Color.White;
            this.lblGross.Location = new System.Drawing.Point(410, 100);
            this.lblGross.Text = "Gross Pay";

            this.lblPAYE.AutoSize = true;
            this.lblPAYE.ForeColor = System.Drawing.Color.White;
            this.lblPAYE.Location = new System.Drawing.Point(390, 130);
            this.lblPAYE.Text = "PAYE Deduction";

            this.lblUIF.AutoSize = true;
            this.lblUIF.ForeColor = System.Drawing.Color.White;
            this.lblUIF.Location = new System.Drawing.Point(410, 160);
            this.lblUIF.Text = "UIF Deduction";

            this.lblMembership.AutoSize = true;
            this.lblMembership.ForeColor = System.Drawing.Color.White;
            this.lblMembership.Location = new System.Drawing.Point(390, 190);
            this.lblMembership.Text = "Membership Fee";

            this.lblTotal.AutoSize = true;
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(390, 220);
            this.lblTotal.Text = "Total Deductions";

            this.lblNet.AutoSize = true;
            this.lblNet.ForeColor = System.Drawing.Color.White;
            this.lblNet.Location = new System.Drawing.Point(420, 250);
            this.lblNet.Text = "Net Pay";

            // OUTPUTS

            this.txtGross.Location = new System.Drawing.Point(520, 100);
            this.txtGross.ReadOnly = true;
            this.txtGross.Size = new System.Drawing.Size(120, 20);

            this.txtPAYE.Location = new System.Drawing.Point(520, 130);
            this.txtPAYE.ReadOnly = true;
            this.txtPAYE.Size = new System.Drawing.Size(120, 20);

            this.txtUIF.Location = new System.Drawing.Point(520, 160);
            this.txtUIF.ReadOnly = true;
            this.txtUIF.Size = new System.Drawing.Size(120, 20);

            this.txtMembership.Location = new System.Drawing.Point(520, 190);
            this.txtMembership.ReadOnly = true;
            this.txtMembership.Size = new System.Drawing.Size(120, 20);

            this.txtTotalDeduction.Location = new System.Drawing.Point(520, 220);
            this.txtTotalDeduction.ReadOnly = true;
            this.txtTotalDeduction.Size = new System.Drawing.Size(120, 20);

            this.txtNetPay.Location = new System.Drawing.Point(520, 250);
            this.txtNetPay.ReadOnly = true;
            this.txtNetPay.Size = new System.Drawing.Size(120, 20);

            // BUTTONS

            this.btnCalculate.Location = new System.Drawing.Point(110, 250);
            this.btnCalculate.Size = new System.Drawing.Size(90, 30);
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            this.btnReset.Location = new System.Drawing.Point(220, 250);
            this.btnReset.Size = new System.Drawing.Size(60, 30);
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            this.btnExit.Location = new System.Drawing.Point(300, 250);
            this.btnExit.Size = new System.Drawing.Size(60, 30);
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // ADD CONTROLS

            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.lblDependents);

            this.Controls.Add(this.lblGross);
            this.Controls.Add(this.lblPAYE);
            this.Controls.Add(this.lblUIF);
            this.Controls.Add(this.lblMembership);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblNet);

            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtHours);
            this.Controls.Add(this.txtDependents);

            this.Controls.Add(this.txtGross);
            this.Controls.Add(this.txtPAYE);
            this.Controls.Add(this.txtUIF);
            this.Controls.Add(this.txtMembership);
            this.Controls.Add(this.txtTotalDeduction);
            this.Controls.Add(this.txtNetPay);

            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnExit);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblDependents;

        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.Label lblPAYE;
        private System.Windows.Forms.Label lblUIF;
        private System.Windows.Forms.Label lblMembership;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblNet;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.TextBox txtDependents;

        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.TextBox txtPAYE;
        private System.Windows.Forms.TextBox txtUIF;
        private System.Windows.Forms.TextBox txtMembership;
        private System.Windows.Forms.TextBox txtTotalDeduction;
        private System.Windows.Forms.TextBox txtNetPay;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExit;
    }
}