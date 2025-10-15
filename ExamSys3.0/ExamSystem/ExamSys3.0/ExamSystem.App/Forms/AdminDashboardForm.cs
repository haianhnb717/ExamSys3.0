using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using test_qltn0310.ExamSystem.App.Controls;
using test_qltn0310.ExamSystem.App.Controls.Pages;
// using test_qltn0310.ExamSystem.App.Pages;

namespace test_qltn0310.ExamSystem.App.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private TableLayoutPanel layout;
        private Panel contentPanel;
        private AdminSidebar sidebar;

        public AdminDashboardForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Exam System - Admin Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250)); // Sidebar width
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));  // Main content
            this.Controls.Add(layout);

            // Sidebar
            sidebar = new AdminSidebar();
            sidebar.PageChanged += OnPageChanged;
            sidebar.SidebarResized += width => layout.ColumnStyles[0].Width = width;
            layout.Controls.Add(sidebar, 0, 0);

            // Main content panel
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke,
                AutoScroll = true
            };
            layout.Controls.Add(contentPanel, 1, 0);

            // Load mặc định trang Dashboard
            LoadDashboardPage();
        }

        private void OnPageChanged(string pageId)
        {
            contentPanel.Controls.Clear();

            switch (pageId)
            {
                case "dashboard":
                    LoadDashboardPage();
                    break;
                case "users":
                    LoadUsersPage();
                    break;
                case "subjects":
                    LoadSubjectsPage();
                    break;
                case "question-bank":
                    LoadQuestionBankPage();
                    break;
                case "blueprints":
                    LoadBlueprintsPage();
                    break;
                case "exams":
                    LoadExamsPage();
                    break;
                case "monitoring":
                    LoadMonitoringPage();
                    break;
                case "reports":
                    LoadReportsPage();
                    break;
                case "settings":
                    LoadSettingsPage();
                    break;
                default:
                    LoadDashboardPage();
                    break;
            }
        }

        // === Dashboard ===
        private void LoadDashboardPage()
        {
            var dashboard = new DashboardPage();
            dashboard.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(dashboard);
        } 
        // === Users Page ===
        private void LoadUsersPage()
        {
            // var panel = CreateSimpleCard("Quản lý người dùng", "Thêm, sửa, xóa và phân quyền tài khoản người dùng.");
            // contentPanel.Controls.Add(panel);
            var page = new UserManagementPage();
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
        }

        // === Subjects Page ===
        private void LoadSubjectsPage()
        {
            // var panel = CreateSimpleCard("Quản lý môn học", "Xem, thêm hoặc chỉnh sửa thông tin các môn học.");
            // contentPanel.Controls.Add(panel);
            contentPanel.Controls.Clear();
            var page = new SubjectManagementPage();
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
        }

        // === Question Bank Page ===
        private void LoadQuestionBankPage()
        {
            var panel = CreateSimpleCard("Ngân hàng câu hỏi", "Quản lý danh sách câu hỏi trắc nghiệm của từng môn học.");
            contentPanel.Controls.Add(panel);

            //contentPanel.Controls.Clear();
            //var page = new QuestionBankPage();
            // page.Dock = DockStyle.Fill;
            //contentPanel.Controls.Add(page);
        }

        // === Blueprints Page ===
        private void LoadBlueprintsPage()
        {
            var panel = CreateSimpleCard("Ma trận đề thi", "Tạo và chỉnh sửa cấu trúc ma trận đề thi.");
            contentPanel.Controls.Add(panel);
        }

        // === Exams Page ===
        private void LoadExamsPage()
        {
            var panel = CreateSimpleCard("Kỳ thi & Lịch thi", "Xem danh sách các kỳ thi và lịch trình tổ chức.");
            contentPanel.Controls.Add(panel);
        }

        // === Monitoring Page ===
        private void LoadMonitoringPage()
        {
            var panel = CreateSimpleCard("Giám sát thi", "Theo dõi tình trạng làm bài thi trực tiếp của sinh viên.");
            contentPanel.Controls.Add(panel);
        }

        // === Reports Page ===
        private void LoadReportsPage()
        {
            var panel = CreateSimpleCard("Báo cáo thống kê", "Xem các báo cáo và biểu đồ thống kê kết quả thi.");
            contentPanel.Controls.Add(panel);
        }

        // === Settings Page ===
        private void LoadSettingsPage()
        {
            var panel = CreateSimpleCard("Cài đặt hệ thống", "Điều chỉnh các tùy chọn cấu hình và quyền truy cập.");
            contentPanel.Controls.Add(panel);
        }

        // === Utility UI Builders ===
        private Panel CreateKpiCard(string title, string value, Color color)
        {
            var card = new Panel
            {
                Width = 200,
                Height = 100,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                AutoSize = true,
                Top = 10,
                Left = 10
            };
            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Top = 40,
                Left = 10
            };
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            return card;
        }

        private Panel CreateSimpleCard(string title, string description)
        {
            var card = new Panel
            {
                Width = contentPanel.Width - 40,
                Height = 200,
                Top = 50,
                Left = 20,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Top = 20,
                Left = 20
            };
            var lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Top = 60,
                Left = 20,
                ForeColor = Color.Gray
            };
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDesc);
            return card;
        }
    }
}
