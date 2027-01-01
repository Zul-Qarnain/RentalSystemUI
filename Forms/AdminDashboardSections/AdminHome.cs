using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using RentalSystemUI.Services;
using AntdUI;

namespace RentalSystemUI.Forms.AdminDashboardSections
{
    public class AdminHome : Form
    {
        private readonly AdminService _adminService = new AdminService();
        private FlowLayoutPanel _statsPanel = null!;

        public AdminHome()
        {
            // Skip runtime code in designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            BuildUI();
            LoadStats();
        }

        private void BuildUI()
        {
            BackColor = Styles.Page;
            Padding = new Padding(0);

            var root = new System.Windows.Forms.Panel { Dock = DockStyle.Fill, BackColor = BackColor, Padding = new Padding(20) };

            var header = new AntdUI.Label
            {
                Text = "Admin Overview",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 54,
                ForeColor = Styles.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var sub = new AntdUI.Label
            {
                Text = "System summary and key metrics",
                Font = Styles.SubHeader,
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = Styles.TextSecondary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _statsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(0, 8, 0, 0)
            };

            root.Controls.Add(_statsPanel);
            root.Controls.Add(sub);
            root.Controls.Add(header);

            Controls.Add(root);
        }

        private void LoadStats()
        {
            if (_statsPanel == null) return;

            var stats = _adminService.GetStats();
            _statsPanel.Controls.Clear();

            string GetStatString(string key)
            {
                if (stats == null) return "0";
                if (!stats.TryGetValue(key, out var v) || v == null) return "0";
                return v.ToString() ?? "0";
            }

            _statsPanel.Controls.Add(CreateStatCard("Total Users", GetStatString("TotalUsers"), Styles.Blue));
            _statsPanel.Controls.Add(CreateStatCard("Landlords", GetStatString("TotalLandlords"), Styles.Success));
            _statsPanel.Controls.Add(CreateStatCard("Tenants", GetStatString("TotalTenants"), Styles.Warning));
            _statsPanel.Controls.Add(CreateStatCard("Transactions", GetStatString("TotalTransactions"), Styles.Purple));

            decimal revenue = 0m;
            if (stats != null && stats.TryGetValue("TotalRevenue", out var revObj) && revObj != null)
            {
                try { revenue = Convert.ToDecimal(revObj); } catch { }
            }
            _statsPanel.Controls.Add(CreateStatCard("Total Revenue", $"৳{revenue:N0}", Styles.Error));
        }

        private Control CreateStatCard(string title, string value, Color color)
        {
            var card = new AntdUI.Panel
            {
                Size = new Size(260, 140),
                BackColor = Styles.Surface,
                Padding = new Padding(20),
                Radius = Styles.RadiusCard,
                Margin = new Padding(0, 0, 18, 18)
            };

            var lblTitle = new AntdUI.Label
            {
                Text = title,
                Font = Styles.SubHeader,
                ForeColor = Styles.TextSecondary,
                Dock = DockStyle.Top,
                Height = 28
            };

            var lblValue = new AntdUI.Label
            {
                Text = value ?? "0",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = color,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);

            return card;
        }
    }
}
