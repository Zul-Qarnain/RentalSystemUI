using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using RentalSystemUI.Services;
using AntdUI;

namespace RentalSystemUI.Forms.AdminDashboardSections
{
    public class AdminTransactions : Form
    {
        private readonly AdminService _adminService = new AdminService();
        private FlowLayoutPanel _flow = null!;

        public AdminTransactions()
        {
            // Skip runtime code in designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            BuildUI();
            LoadTransactions();
        }

        private void BuildUI()
        {
            BackColor = Styles.Page;
            Padding = new Padding(20);

            var headerWrap = new System.Windows.Forms.Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.Transparent };

            var header = new AntdUI.Label
            {
                Text = "Payment History",
                Font = Styles.Header,
                Dock = DockStyle.Fill,
                Height = 60
            };

            var btnRefresh = new AntdUI.Button
            {
                Text = "Refresh",
                Type = TTypeMini.Primary,
                BackColor = Styles.Blue,
                ForeColor = Color.White,
                Radius = Styles.RadiusControl,
                Size = new Size(120, 44),
                Location = new Point(980, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnRefresh.Click += (s, e) => LoadTransactions();

            headerWrap.Controls.Add(btnRefresh);
            headerWrap.Controls.Add(header);

            _flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            Controls.Add(_flow);
            Controls.Add(headerWrap);
        }

        private void LoadTransactions()
        {
            if (_flow == null) return;

            _flow.Controls.Clear();
            DataTable dt;

            try
            {
                dt = _adminService.GetAllTransactions();
            }
            catch (Exception)
            {
                _flow.Controls.Add(new AntdUI.Label { Text = "Failed to load transactions.", AutoSize = true, ForeColor = Styles.TextSecondary });
                return;
            }

            if (dt.Rows.Count == 0)
            {
                _flow.Controls.Add(new AntdUI.Label { Text = "No transactions found. Make sure bookings are approved and payments are submitted.", AutoSize = true, ForeColor = Styles.TextSecondary });
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                _flow.Controls.Add(CreateTransactionRow(row));
            }
        }

        private Control CreateTransactionRow(DataRow row)
        {
            string id = row["PaymentID"].ToString() ?? "";
            string amount = Convert.ToDecimal(row["Amount"]).ToString("N0");
            string method = row["Method"].ToString() ?? "";
            string status = row["Status"].ToString() ?? "";

            DateTime dt = DateTime.MinValue;
            try { dt = Convert.ToDateTime(row["PaymentDate"]); } catch { }
            string date = dt == DateTime.MinValue ? "N/A" : dt.ToString("dd MMM yyyy HH:mm");

            string payer = row["PayerName"].ToString() ?? "";
            string payerEmail = row.Table.Columns.Contains("PayerEmail") ? (row["PayerEmail"].ToString() ?? "") : "";
            string payerPhone = row.Table.Columns.Contains("PayerPhone") ? (row["PayerPhone"].ToString() ?? "") : "";

            var panel = new AntdUI.Panel
            {
                Size = new Size(1100, 88),
                BackColor = Styles.Surface,
                ForeColor = Styles.TextPrimary,
                Radius = Styles.RadiusCard,
                Margin = new Padding(0, 0, 0, 8),
                Padding = new Padding(16)
            };

            var lblId = new AntdUI.Label { Text = "#" + id, Width = 80, Height = 22, AutoSize = false, Location = new Point(15, 18), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Styles.TextPrimary, BackColor = Color.White };

            var lblPayer = new AntdUI.Label { Text = payer, Width = 300, Height = 22, AutoSize = false, Location = new Point(100, 16), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Styles.TextPrimary, BackColor = Color.White };
            var lblPayer2 = new AntdUI.Label { Text = $"{payerEmail}   {payerPhone}", Width = 340, Height = 20, AutoSize = false, Location = new Point(100, 44), Font = Styles.Normal, ForeColor = Styles.TextSecondary, BackColor = Color.White };

            var lblAmount = new AntdUI.Label { Text = "৳" + amount, Width = 160, Height = 22, AutoSize = false, Location = new Point(460, 30), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Styles.Blue, BackColor = Color.White };
            var lblMethod = new AntdUI.Label { Text = method, Width = 120, Height = 22, AutoSize = false, Location = new Point(630, 30), Font = Styles.Normal, ForeColor = Styles.TextPrimary, BackColor = Color.White };
            var lblDate = new AntdUI.Label { Text = date, Width = 200, Height = 22, AutoSize = false, Location = new Point(770, 30), Font = Styles.Normal, ForeColor = Styles.TextSecondary, BackColor = Color.White };

            var ok = status.Equals("verified", StringComparison.OrdinalIgnoreCase);
            var lblStatus = new AntdUI.Label
            {
                Text = status,
                Width = 110,
                Location = new Point(985, 28),
                Font = Styles.Bold,
                ForeColor = ok ? Styles.SuccessText : Styles.ErrorText,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = ok ? Styles.SuccessBg : Styles.ErrorBg
            };

            panel.Controls.Add(lblId);
            panel.Controls.Add(lblPayer);
            panel.Controls.Add(lblPayer2);
            panel.Controls.Add(lblAmount);
            panel.Controls.Add(lblMethod);
            panel.Controls.Add(lblDate);
            panel.Controls.Add(lblStatus);

            return panel;
        }
    }
}
