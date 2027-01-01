using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Messages: conversation list + thread + send box (demo mutations in memory).</summary>
    public partial class MessagesView : UserControl
    {
        private readonly RentalContext _ctx;
        private int _activeOtherUserId;
        private readonly StackPanel _conversationList = new() { Spacing = 6 };
        private readonly StackPanel _thread = new() { Spacing = 8 };
        private readonly TextBox _compose = new() { Watermark = "Write a message" };
        private readonly TextBlock _message = UiKit.Text("", "secondaryText");

        public MessagesView(RentalContext ctx)
        {
            _ctx = ctx;

            var root = new Grid { ColumnDefinitions = new ColumnDefinitions("300,*") };

            var left = new Border { Classes = { "card" }, Margin = new global::Avalonia.Thickness(0, 0, 12, 0) };
            var leftPanel = new StackPanel { Spacing = 8 };
            leftPanel.Children.Add(UiKit.Text("Conversations", "sectionTitle"));
            leftPanel.Children.Add(_conversationList);
            left.Child = leftPanel;
            root.Children.Add(left);

            var right = new Border { Classes = { "card" } };
            var rightPanel = new StackPanel { Spacing = 10 };
            rightPanel.Children.Add(UiKit.Text("Messages", "pageTitle"));
            rightPanel.Children.Add(_thread);

            var composeRow = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            composeRow.Children.Add(_compose);
            var send = new Button { Content = "Send", Classes = { "accent" }, VerticalAlignment = VerticalAlignment.Center };
            send.Click += (_, _) => Send();
            Grid.SetColumn(send, 1);
            composeRow.Children.Add(send);
            rightPanel.Children.Add(composeRow);

            _message.IsVisible = false;
            rightPanel.Children.Add(_message);
            right.Child = rightPanel;
            Grid.SetColumn(right, 1);
            root.Children.Add(right);

            Content = root;
            ReloadConversations();
        }

        private void ReloadConversations()
        {
            _conversationList.Children.Clear();
            var userId = _ctx.CurrentUser?.UserID ?? 0;

            var others = _ctx.Data.Messages
                .Where(m => m.SenderID == userId || m.ReceiverID == userId)
                .Select(m => m.SenderID == userId ? m.ReceiverID : m.SenderID)
                .Distinct()
                .ToList();

            if (others.Count == 0)
            {
                _conversationList.Children.Add(UiKit.Text("No conversations yet.", "secondaryText"));
                _thread.Children.Clear();
                return;
            }

            if (_activeOtherUserId == 0 || !others.Contains(_activeOtherUserId))
            {
                _activeOtherUserId = others[0];
            }

            foreach (var otherId in others)
            {
                var other = _ctx.Data.Users.FirstOrDefault(u => u.UserID == otherId);
                var last = _ctx.Data.Messages
                    .Where(m => (m.SenderID == userId && m.ReceiverID == otherId) || (m.SenderID == otherId && m.ReceiverID == userId))
                    .OrderByDescending(m => m.CreatedAt)
                    .FirstOrDefault();

                var button = new Button
                {
                    Classes = { "nav" },
                    HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch,
                };
                var preview = new StackPanel { Spacing = 2 };
                preview.Children.Add(UiKit.Text(other?.FullName ?? $"User {otherId}", "cardTitle"));
                var previewText = UiKit.Text(last?.Content ?? "", "secondaryText");
                previewText.TextTrimming = TextTrimming.CharacterEllipsis;
                previewText.MaxWidth = 260;
                preview.Children.Add(previewText);
                button.Content = preview;
                button.Click += (_, _) => { _activeOtherUserId = otherId; ReloadConversations(); };
                _conversationList.Children.Add(button);
            }

            ReloadThread();
        }

        private void ReloadThread()
        {
            _thread.Children.Clear();
            var userId = _ctx.CurrentUser?.UserID ?? 0;
            var other = _ctx.Data.Users.FirstOrDefault(u => u.UserID == _activeOtherUserId);

            _thread.Children.Add(UiKit.Text($"Conversation with {other?.FullName ?? "unknown user"}", "sectionTitle"));

            var messages = _ctx.Data.Messages
                .Where(m => (m.SenderID == userId && m.ReceiverID == _activeOtherUserId) || (m.SenderID == _activeOtherUserId && m.ReceiverID == userId))
                .OrderBy(m => m.CreatedAt)
                .ToList();

            if (messages.Count == 0)
            {
                _thread.Children.Add(UiKit.Text("No messages in this thread yet.", "mutedText"));
            }

            foreach (var m in messages)
            {
                var mine = m.SenderID == userId;
                var bubble = new Border
                {
                    Classes = { "card" },
                    Padding = new global::Avalonia.Thickness(10, 6),
                    HorizontalAlignment = mine ? global::Avalonia.Layout.HorizontalAlignment.Right : global::Avalonia.Layout.HorizontalAlignment.Left,
                    MaxWidth = 420,
                };
                var textPanel = new StackPanel { Spacing = 2 };
                textPanel.Children.Add(UiKit.Text(m.Content, null));
                textPanel.Children.Add(UiKit.Text($"{m.SenderName} - {m.CreatedAt:g}", "mutedText"));
                bubble.Child = textPanel;
                _thread.Children.Add(bubble);
            }
        }

        private void Send()
        {
            var content = _compose.Text?.Trim();
            if (string.IsNullOrEmpty(content))
            {
                _message.Text = "Write a message first.";
                _message.IsVisible = true;
                return;
            }

            if (!_ctx.Data.IsDemo)
            {
                _message.Text = _ctx.Data.StatusMessage;
                _message.IsVisible = true;
                return;
            }

            var user = _ctx.CurrentUser!;
            _ctx.Data.SendMessage(new Message
            {
                SenderID = user.UserID,
                ReceiverID = _activeOtherUserId,
                PropertyID = _ctx.Data.Messages.FirstOrDefault(m => m.SenderID == user.UserID || m.ReceiverID == user.UserID)?.PropertyID ?? 1,
                Content = content,
                SenderName = user.FullName,
            });

            _compose.Text = "";
            _message.Text = "Message sent (demo - not persisted).";
            _message.IsVisible = true;
            ReloadConversations();
        }
    }
}
