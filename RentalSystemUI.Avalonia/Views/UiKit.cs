using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Small helpers for building consistent cards, badges and rows in code-behind.</summary>
    public static class UiKit
    {
        public static TextBlock Text(string content, string? cssClass = null)
        {
            var t = new TextBlock { Text = content, TextWrapping = TextWrapping.Wrap };
            if (cssClass != null) t.Classes.Add(cssClass);
            return t;
        }

        public static Border Card(string title, string value, string? subtitle = null)
        {
            var panel = new StackPanel { Spacing = 4 };
            panel.Children.Add(Text(title, "secondaryText"));
            panel.Children.Add(Text(value, "statValue"));
            if (!string.IsNullOrEmpty(subtitle)) panel.Children.Add(Text(subtitle, "mutedText"));

            return new Border
            {
                Classes = { "card" },
                Child = panel,
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
        }

        public static Border Badge(string text, string kind = "neutral")
        {
            var badge = new Border { Classes = { "badge", kind } };
            badge.Child = Text(text, null);
            return badge;
        }

        /// <summary>Maps a status string to a badge kind (success/warning/error/neutral).</summary>
        public static string BadgeKindForStatus(string? status) => status?.ToLowerInvariant() switch
        {
            "approved" or "verified" or "paid" or "accepted" or "available" or "resolved" => "success",
            "pending" or "overdue" => "warning",
            "rejected" or "failed" or "terminated" => "error",
            _ => "neutral",
        };

        public static Border BadgeForStatus(string? status)
            => Badge(status ?? "Unknown", BadgeKindForStatus(status));

        public static StackPanel Field(string label, Control input)
        {
            var panel = new StackPanel { Spacing = 4 };
            panel.Children.Add(Text(label, "fieldLabel"));
            panel.Children.Add(input);
            return panel;
        }

        /// <summary>Empty-state panel with a friendly sentence-case message.</summary>
        public static Border EmptyState(string message)
        {
            var panel = new StackPanel { Spacing = 8, HorizontalAlignment = HorizontalAlignment.Center };
            panel.Children.Add(Text(message, "secondaryText"));
            return new Border
            {
                Classes = { "card" },
                Child = panel,
                Padding = new global::Avalonia.Thickness(32, 24),
            };
        }

        /// <summary>Info banner (used for demo-mode / not-wired notices).</summary>
        public static Border Banner(string message, string kind = "neutral")
        {
            var border = new Border { Classes = { "badge", kind }, Padding = new global::Avalonia.Thickness(12, 8) };
            border.Child = Text(message, null);
            border.HorizontalAlignment = HorizontalAlignment.Stretch;
            return border;
        }
    }
}
