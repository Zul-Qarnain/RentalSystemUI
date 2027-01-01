using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using RentalSystemUI.Data;
using RentalSystemUI.Services;

namespace RentalSystemUI.Forms.DashboardSections
{
    public class MyRentals : Form
    {
        private readonly int _tenantId;
        private readonly TenantService _service = new TenantService();

        private readonly FlowLayoutPanel _flow = new FlowLayoutPanel();

        public MyRentals(int tenantId)
        {
            _tenantId = tenantId;

            BackColor = Styles.Page;
            Padding = new Padding(12);

            _flow.Dock = DockStyle.Fill;
            _flow.FlowDirection = FlowDirection.TopDown;
            _flow.WrapContents = false;
            _flow.AutoScroll = true;

            Controls.Add(_flow);

            Load += (s, e) => LoadData();
        }

        private void LoadData()
        {
            _flow.Controls.Clear();

            var rentals = _service.GetRentals(_tenantId);
            if (rentals.Count == 0)
            {
                _flow.Controls.Add(new AntdUI.Label
                {
                    Text = "No active rentals. Book a property to see it here.",
                    AutoSize = true,
                    ForeColor = Styles.TextGray,
                    Font = Styles.SubHeader
                });
                return;
            }

            foreach (var r in rentals.OrderByDescending(x => x.CreatedAt))
            {
                _flow.Controls.Add(CreateRentalCard(r));
            }
        }

        private Control CreateRentalCard(TenantRental r)
        {
            var card = new AntdUI.Panel
            {
                Width = 1100,
                Height = 132,
                Radius = Styles.RadiusCard,
                Shadow = 8,
                Margin = new Padding(0, 0, 0, 16),
                BackColor = Styles.Surface
            };

            // Left stripe
            var stripeColor = r.Status == "Accepted" ? Styles.Success : Styles.Warning;
            if (r.Status == "Cancelled" || r.Status == "Rejected") stripeColor = Styles.Error;
            card.Controls.Add(new System.Windows.Forms.Panel { Dock = DockStyle.Left, Width = 8, BackColor = stripeColor });

            // Title
            var lblTitle = new AntdUI.Label
            {
                Text = r.PropertyTitle,
                Font = Styles.CardTitle,
                ForeColor = Styles.DarkBlue,
                Location = new Point(30, 20),
                MaximumSize = new Size(500, 0),
                AutoEllipsis = true,
                AutoSize = true
            };

            var lblAddr = new AntdUI.Label
            {
                Text = r.PropertyAddress,
                Font = Styles.Normal,
                ForeColor = Styles.TextGray,
                Location = new Point(30, 48),
                MaximumSize = new Size(500, 0),
                AutoEllipsis = true,
                AutoSize = true
            };

            var lblPrice = new AntdUI.Label
            {
                Text = $"৳{r.MonthlyRent:N0} / month",
                Font = Styles.Bold,
                ForeColor = Styles.Blue,
                Location = new Point(30, 78),
                AutoSize = true
            };

            var badgeBg = r.Status == "Accepted" ? Styles.SuccessBg : Styles.WarningBg;
            var badgeFg = r.Status == "Accepted" ? Styles.SuccessText : Styles.WarningText;
            if (r.Status == "Cancelled" || r.Status == "Rejected") { badgeBg = Styles.ErrorBg; badgeFg = Styles.ErrorText; }

            var badge = new AntdUI.Button
            {
                Text = r.Status,
                BackColor = badgeBg,
                ForeColor = badgeFg,
                Location = new Point(card.Width - 190, 20),
                Size = new Size(160, 30),
                Radius = 8,
                Type = TTypeMini.Default,
                BorderWidth = 0,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = Styles.Bold
            };

            // Cancel is only allowed for Accepted.
            var btnCancel = new AntdUI.Button
            {
                Text = "Cancel",
                Type = TTypeMini.Default,
                ForeColor = Styles.RedTxt,
                BackColor = Styles.White,
                BorderWidth = 1,
                Radius = 8,
                Size = new Size(120, 36),
                Location = new Point(card.Width - 270, 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Enabled = r.Status == "Accepted"
            };
            btnCancel.Click += (s, e) =>
            {
                var result = MessageBox.Show(this, "Cancel this rental?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.OK)
                {
                    _service.CancelRental(r.BookingId, _tenantId);
                    LoadData();
                }
            };

            // Pay: opens Payment form (existing) and refreshes after
            var btnPay = new AntdUI.Button
            {
                Text = "Pay",
                Type = TTypeMini.Primary,
                Radius = 8,
                Size = new Size(120, 36),
                Location = new Point(card.Width - 140, 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Enabled = r.Status == "Accepted"
            };

            btnPay.Click += (s, e) =>
            {
                using (var payment = new RentalSystemUI.Forms.Payment(bookingId: r.BookingId))
                {
                    payment.ShowDialog(this);
                    LoadData();
                }
            };

            // BUTTON LOGIC
            // Cancel: Allowed if Pending or Approved (and not yet Rented? Actually Approved means Rented, but if not moved in yet...)
            // Simplification: Allow cancel if Approved or Pending.
            btnCancel.Enabled = r.Status == "Pending" || r.Status == "Approved";

            // If Approved AND Paid, show REFUND logic
            if (r.Status == "Approved" && r.IsPaid)
            {
                btnPay.Visible = false; // Already paid
                
                if (string.IsNullOrEmpty(r.RefundStatus))
                {
                    var btnRefund = new AntdUI.Button
                    {
                        Text = "Request Refund",
                        Type = TTypeMini.Warn,
                        Radius = 8,
                        Size = new Size(130, 36),
                        Location = new Point(card.Width - 150, 70),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };
                    btnRefund.Click += (s, e) =>
                    {
                        string reason = Microsoft.VisualBasic.Interaction.InputBox("Enter reason for refund:", "Request Refund", "Change of plans");
                        if (!string.IsNullOrWhiteSpace(reason))
                        {
                            if(_service.RequestRefund(r.BookingId, reason)) 
                            { 
                                MessageBox.Show("Refund requested successfully."); 
                                LoadData(); 
                            }
                            else 
                            { 
                                MessageBox.Show("Failed to request refund."); 
                            }
                        }
                    };
                    card.Controls.Add(btnRefund);
                }
                else
                {
                    var lblRefundStatus = new AntdUI.Label
                    {
                        Text = "Refund: " + r.RefundStatus,
                        ForeColor = Styles.OrangeTxt,
                        Font = Styles.Bold,
                        Location = new Point(card.Width - 160, 75),
                        AutoSize = true,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };
                    card.Controls.Add(lblRefundStatus);
                    btnCancel.Visible = false; // Hide cancel if refund flow active
                }
            }
            else if (r.Status == "Approved" && !r.IsPaid)
            {
                // Show Pay button
                btnPay.Visible = true;
            }
            else
            {
                btnPay.Visible = false;
            }


            card.Controls.Add(btnPay);
            card.Controls.Add(btnCancel);
            card.Controls.Add(badge);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblAddr);
            card.Controls.Add(lblTitle);

            return card;
        }
    }
}
