using System;
using System.Drawing;
using System.Windows.Forms;

namespace test_qltn0310.ExamSystem.App.Controls
{
    public partial class AdminSidebar : UserControl
    {
        private bool isCollapsed = false;
        private FlowLayoutPanel menuPanel;
        private Button toggleButton;
        private Button activeButton;

        public event Action<string> PageChanged;
        public event Action<int> SidebarResized;

        private const int ExpandedWidth = 250;
        private const int CollapsedWidth = 140;

        public AdminSidebar()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            this.BackColor = Color.White;
            this.Width = ExpandedWidth;
            this.Dock = DockStyle.Left;
            this.BorderStyle = BorderStyle.FixedSingle;

            // === HEADER ===
            var header = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding = new Padding(10, 10, 10, 10)
            };

            var lblTitle = new Label
            {
                Text = "Exam System",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Left = 10,
                Top = 15
            };

            toggleButton = new Button
            {
                Text = "⇔",
                Width = 35,
                Height = 30,
                Top = 10,
                Left = ExpandedWidth - 50,
                FlatStyle = FlatStyle.Flat
            };
            toggleButton.FlatAppearance.BorderSize = 0;
            toggleButton.Click += (s, e) => ToggleSidebar();

            header.Controls.Add(lblTitle);
            header.Controls.Add(toggleButton);
            

            // === MENU PANEL ===
            menuPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                AutoScroll = true,
                WrapContents = false,
                Padding = new Padding(5, 15, 5, 10),  // 🔹 thêm khoảng cách trên (15px)
                BackColor = Color.White
            };
            this.Controls.Add(menuPanel);
            this.Controls.Add(header);

            // === MENU ITEMS ===
            AddMenuItem("dashboard", "Dashboard", "Dash");
            AddMenuItem("users", "Quản lý người dùng", "Người dùng");
            AddMenuItem("subjects", "Môn học", "Môn học");
            AddMenuItem("question-bank", "Ngân hàng câu hỏi", "Câu hỏi");
            AddMenuItem("blueprints", "Ma trận đề thi", "Đề thi");
            AddMenuItem("exams", "Kỳ thi & Lịch trình", "Kỳ thi");
            // AddMenuItem("monitoring", "Giám sát trực tiếp", "Giám sát");
            AddMenuItem("reports", "Báo cáo thống kê", "Báo cáo");
            // AddMenuItem("settings", "Cài đặt hệ thống", "Cài đặt");

            // Đặt Dashboard làm mục mặc định
            if (menuPanel.Controls.Count > 0 && menuPanel.Controls[0] is Button firstBtn)
                HighlightButton(firstBtn);
        }

        private void AddMenuItem(string id, string fullLabel, string shortLabel)
        {
            var btn = new Button
            {
                Text = fullLabel,
                Tag = new Tuple<string, string, string>(id, fullLabel, shortLabel),
                Width = ExpandedWidth - 20,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Margin = new Padding(0, 4, 0, 4) // 🔹 khoảng cách giữa các nút
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 235, 235);

            btn.Click += (s, e) =>
            {
                HighlightButton(btn);
                PageChanged?.Invoke(id);
            };

            menuPanel.Controls.Add(btn);
        }

        private void HighlightButton(Button btn)
        {
            if (activeButton != null)
                activeButton.BackColor = Color.White;

            activeButton = btn;
            if (btn != null)
                btn.BackColor = Color.FromArgb(220, 235, 255);
        }

        private void ToggleSidebar()
        {
            isCollapsed = !isCollapsed;
            this.Width = isCollapsed ? CollapsedWidth : ExpandedWidth;

            foreach (Control ctrl in menuPanel.Controls)
            {
                if (ctrl is Button btn)
                {
                    var data = (Tuple<string, string, string>)btn.Tag;
                    btn.Text = isCollapsed ? data.Item3 : data.Item2;
                    btn.Width = this.Width - 20;
                }
            }

            toggleButton.Left = this.Width - 50;
            SidebarResized?.Invoke(this.Width);
        }
    }
}
