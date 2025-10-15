using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace test_qltn0310.ExamSystem.App.Forms
{
    public partial class QuestionBankForm : Form
    {
        private List<Question> questionBankData;
        private List<Question> filteredQuestions;
        private Question selectedQuestion;

        private DataGridView dgvQuestions;
        private ComboBox cbSubject, cbChapter, cbDifficulty, cbStatus, cbCreator;
        private TextBox txtSearch;
        private Button btnApproveBulk, btnRejectBulk, btnAdd, btnExport;
        private Panel pnlDetails;

        public QuestionBankForm()
        {
            InitializeComponent();
            InitializeData();
            InitializeUI();
            ApplyFilter();
        }

        // ---------- DỮ LIỆU MẪU ----------
        private void InitializeData()
        {
            questionBankData = new List<Question>
            {
                new Question
                {
                    Id = 101,
                    Content = "Which SQL statement is used to retrieve data from a database?",
                    Options = new Dictionary<string, string>{{"A","DELETE"},{"B","UPDATE"},{"C","SELECT"},{"D","INSERT"}},
                    Correct = "C",
                    Difficulty = "Dễ",
                    Chapter = "Chương 1: Cơ bản SQL",
                    CreatedBy = "TS. Nguyễn Văn An",
                    Status = "APPROVED",
                    CreatedAt = "2024-09-10",
                    Subject = "Cơ sở dữ liệu",
                    Department = "Khoa CNTT",
                    LastModified = "2024-09-15",
                    Reviewers = new List<string>{"PGS. Trần Thị Bình","TS. Lê Văn Cường"},
                    EditHistory = new List<EditHistoryEntry>
                    {
                        new EditHistoryEntry{Date="2024-09-10", Action="Tạo câu hỏi", By="TS. Nguyễn Văn An"},
                        new EditHistoryEntry{Date="2024-09-15", Action="Phê duyệt", By="PGS. Trần Thị Bình"},
                    }
                },
                new Question
                {
                    Id = 102,
                    Content = "What does HTML stand for?",
                    Options = new Dictionary<string, string>{{"A","Hyperlinks and Text Markup Language"},{"B","Hyper Text Markup Language"},{"C","Home Tool Markup Language"},{"D","Hyper Transfer Text Language"}},
                    Correct = "B",
                    Difficulty = "Trung bình",
                    Chapter = "Chương 1: Giới thiệu Web",
                    CreatedBy = "ThS. Phạm Thị Dung",
                    Status = "PENDING",
                    CreatedAt = "2024-09-12",
                    Subject = "Lập trình Web",
                    Department = "Khoa CNTT",
                    LastModified = "2024-09-13",
                    Reviewers = new List<string>{"TS. Nguyễn Văn An"},
                    EditHistory = new List<EditHistoryEntry>
                    {
                        new EditHistoryEntry{Date="2024-09-12", Action="Tạo câu hỏi", By="ThS. Phạm Thị Dung"},
                    }
                }
            };
        }

        // ---------- KHỞI TẠO GIAO DIỆN ----------
        private void InitializeUI()
        {
            this.Text = "📚 Ngân hàng câu hỏi";
            this.Width = 1200;
            this.Height = 700;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Tiêu đề
            Label lblTitle = new Label
            {
                Text = "📚 Ngân hàng câu hỏi",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10)
            };
            this.Controls.Add(lblTitle);

            // Bộ lọc
            FlowLayoutPanel filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10),
                AutoSize = true
            };

            txtSearch = new TextBox { Width = 180};
            cbSubject = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbChapter = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbDifficulty = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbStatus = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbCreator = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            cbSubject.Items.AddRange(new[] { "Tất cả", "Cơ sở dữ liệu", "Lập trình Web" });
            cbChapter.Items.AddRange(new[] { "Tất cả", "Chương 1", "Chương 2", "Chương 3" });
            cbDifficulty.Items.AddRange(new[] { "Tất cả", "Dễ", "Trung bình", "Khó" });
            cbStatus.Items.AddRange(new[] { "Tất cả", "APPROVED", "PENDING", "DENIED" });
            cbCreator.Items.AddRange(new[] { "Tất cả", "TS. Nguyễn Văn An", "ThS. Phạm Thị Dung" });

            filterPanel.Controls.AddRange(new Control[] { txtSearch, cbSubject, cbChapter, cbDifficulty, cbStatus, cbCreator });
            this.Controls.Add(filterPanel);

            // Bảng câu hỏi
            dgvQuestions = new DataGridView
            {
                Dock = DockStyle.Left,
                Width = 750,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoGenerateColumns = false,
                MultiSelect = true
            };

            // dgvQuestions.AutoGenerateColumns = true;

            dgvQuestions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 50 });
            dgvQuestions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nội dung", DataPropertyName = "Content", Width = 300 });
            dgvQuestions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Độ khó", DataPropertyName = "Difficulty", Width = 100 });
            dgvQuestions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", DataPropertyName = "Status", Width = 100 });
            dgvQuestions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Người tạo", DataPropertyName = "CreatedBy", Width = 150 });

            dgvQuestions.BackgroundColor = Color.White;
            dgvQuestions.DefaultCellStyle.BackColor = Color.White;
            dgvQuestions.EnableHeadersVisualStyles = false;
            dgvQuestions.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;


            dgvQuestions.CellClick += DgvQuestions_CellClick;
            this.Controls.Add(dgvQuestions);

            // Panel chi tiết
            pnlDetails = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                BackColor = Color.WhiteSmoke
            };
            this.Controls.Add(pnlDetails);

            // Các nút chức năng
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Padding = new Padding(10)
            };

            btnApproveBulk = new Button { Text = "✅ Phê duyệt hàng loạt", Width = 170 };
            btnRejectBulk = new Button { Text = "❌ Từ chối hàng loạt", Width = 170 };
            btnAdd = new Button { Text = "➕ Thêm câu hỏi", Width = 150 };
            btnExport = new Button { Text = "⬇️ Xuất Excel", Width = 150 };

            btnApproveBulk.Click += (s, e) => MessageBox.Show("Đã phê duyệt các câu hỏi được chọn.");
            btnRejectBulk.Click += (s, e) => MessageBox.Show("Đã từ chối các câu hỏi được chọn.");
            btnAdd.Click += (s, e) => MessageBox.Show("Chức năng thêm câu hỏi sẽ được cập nhật sau.");
            btnExport.Click += (s, e) => MessageBox.Show("Đang xuất file Excel...");

            buttonPanel.Controls.AddRange(new Control[] { btnApproveBulk, btnRejectBulk, btnAdd, btnExport });
            this.Controls.Add(buttonPanel);

            // Gắn sự kiện lọc
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cbSubject.SelectedIndexChanged += (s, e) => ApplyFilter();
            cbDifficulty.SelectedIndexChanged += (s, e) => ApplyFilter();
            cbStatus.SelectedIndexChanged += (s, e) => ApplyFilter();
            cbCreator.SelectedIndexChanged += (s, e) => ApplyFilter();
        }

        // ---------- LỌC ----------
        private void ApplyFilter()
        {
            string search = txtSearch.Text.ToLower();
            string subject = cbSubject.Text == "Tất cả" ? null : cbSubject.Text;
            string status = cbStatus.Text == "Tất cả" ? null : cbStatus.Text;
            string diff = cbDifficulty.Text == "Tất cả" ? null : cbDifficulty.Text;
            string creator = cbCreator.Text == "Tất cả" ? null : cbCreator.Text;

            filteredQuestions = questionBankData
                .Where(q =>
                    (string.IsNullOrEmpty(search) || q.Content.ToLower().Contains(search)) &&
                    (subject == null || q.Subject == subject) &&
                    (status == null || q.Status == status) &&
                    (diff == null || q.Difficulty == diff) &&
                    (creator == null || q.CreatedBy == creator)
                ).ToList();

            dgvQuestions.DataSource = null;
            dgvQuestions.DataSource = filteredQuestions;
        }

        // ---------- CHI TIẾT ----------
        private void DgvQuestions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedQuestion = filteredQuestions[e.RowIndex];
                ShowQuestionDetails();
            }
        }

        private void ShowQuestionDetails()
        {
            pnlDetails.Controls.Clear();
            if (selectedQuestion == null) return;

            Label lblHeader = new Label
            {
                Text = $"🧩 Chi tiết câu hỏi #{selectedQuestion.Id}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30
            };
            pnlDetails.Controls.Add(lblHeader);

            Label lblContent = new Label
            {
                Text = "Nội dung: " + selectedQuestion.Content,
                AutoSize = true,
                MaximumSize = new Size(pnlDetails.Width - 30, 0),
                Top = 40
            };
            pnlDetails.Controls.Add(lblContent);

            int y = 80;
            foreach (var opt in selectedQuestion.Options)
            {
                Label lblOpt = new Label
                {
                    Text = $"{opt.Key}. {opt.Value}" + (opt.Key == selectedQuestion.Correct ? " ✅" : ""),
                    Top = y,
                    AutoSize = true
                };
                pnlDetails.Controls.Add(lblOpt);
                y += 25;
            }

            Label lblInfo = new Label
            {
                Text = $"Độ khó: {selectedQuestion.Difficulty} | Trạng thái: {selectedQuestion.Status} | Người tạo: {selectedQuestion.CreatedBy}",
                Top = y + 20,
                AutoSize = true
            };
            pnlDetails.Controls.Add(lblInfo);
        }
    }

    // ---------- MODEL ----------
    public class Question
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public Dictionary<string, string> Options { get; set; }
        public string Correct { get; set; }
        public string Difficulty { get; set; }
        public string Chapter { get; set; }
        public string CreatedBy { get; set; }
        public string Status { get; set; }
        public string CreatedAt { get; set; }
        public string Subject { get; set; }
        public string Department { get; set; }
        public string LastModified { get; set; }
        public List<string> Reviewers { get; set; }
        public List<EditHistoryEntry> EditHistory { get; set; }
    }

    public class EditHistoryEntry
    {
        public string Date { get; set; }
        public string Action { get; set; }
        public string By { get; set; }
    }
}

