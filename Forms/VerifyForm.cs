using System;
using System.Drawing;
using System.Windows.Forms;
using AntdUI;

namespace RentalSystemUI.Forms
{
    public partial class VerifyForm : Form
    {
        public string InputValue { get; private set; } = "";
        public event EventHandler? ResendRequested;
        private int timeLeft = 60;

        // Constructor accepting 4 arguments
        public VerifyForm(string title, string placeholder, bool isPassword = false, bool enableTimer = false)
        {
            InitializeComponent();

            // Safe UI setting
            if (lblTitle != null) lblTitle.Text = title;
            if (txtInput != null)
            {
                txtInput.PlaceholderText = placeholder;
                if (isPassword) txtInput.UseSystemPasswordChar = true;
            }

            // Timer Logic
            if (enableTimer)
            {
                if (timer1 != null) timer1.Start();
                if (linkResend != null)
                {
                    linkResend.Enabled = false;
                    linkResend.LinkColor = Color.Gray;
                    linkResend.Visible = true;
                }
                if (lblTimer != null)
                {
                    lblTimer.Visible = true;
                    lblTimer.Text = "Resend in: 01:00"; // timeLeft starts at 60
                }
            }
            else
            {
                if (lblTimer != null) lblTimer.Visible = false;
                if (linkResend != null) linkResend.Visible = false;

                // No timer row: pull the buttons up under the input
                if (btnCancel != null) btnCancel.Location = new Point(20, 124);
                if (btnConfirm != null) btnConfirm.Location = new Point(200, 124);
                this.ClientSize = new Size(380, 184);
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                AntdUI.Message.error(this, "Field cannot be empty.");
                return;
            }

            InputValue = txtInput.Text.Trim(); // Store input
            this.DialogResult = DialogResult.OK; // Important: This tells Form1 "Success"
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                lblTimer.Text = $"Resend in: {timeLeft / 60:00}:{timeLeft % 60:00}";
            }
            else
            {
                timer1.Stop();
                lblTimer.Text = "Code expired?";
                linkResend.Enabled = true;
                linkResend.LinkColor = RentalSystemUI.Styles.Accent;
            }
        }

        private void linkResend_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            timeLeft = 60;
            timer1.Start();
            linkResend.Enabled = false;
            linkResend.LinkColor = Color.Gray;
            ResendRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}