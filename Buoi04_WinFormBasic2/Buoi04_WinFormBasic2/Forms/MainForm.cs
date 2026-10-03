using System;
using System.Drawing;
using System.Windows.Forms;

namespace Buoi04_WinFormBasic2.Forms
{
    /// <summary>
    /// MainForm - Menu trung tâm điều hướng tất cả 6 bài tập Thực hành 04d (WinForm Basic 2)
    /// </summary>
    public class MainForm : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tblLayout;
        private Button btnExit;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "LẬP TRÌNH WINDOW FORM CƠ BẢN {2} - THỰC HÀNH 04d";
            this.Size = new Size(860, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.FromArgb(240, 243, 248);

            lblTitle = new Label
            {
                Text = "BÀI TẬP THỰC HÀNH WINDOWS FORMS CƠ BẢN 2",
                Dock = DockStyle.Top,
                Height = 55,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73)
            };

            lblSubtitle = new Label
            {
                Text = "Học phần: Ngôn ngữ Lập trình C# (.NET) | Sinh viên: Phạm Văn Tuyên",
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Color.FromArgb(108, 117, 125)
            };

            tblLayout = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 3,
                Location = new Point(40, 95),
                Size = new Size(760, 430),
                BackColor = Color.Transparent
            };
            tblLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

            // Card 1: Bài Mẫu 1
            Button btnMau1 = CreateMenuButton(
                "1. Bài Mẫu 1: Máy Tính +, -, x, /",
                "Phép tính 2 số, ErrorProvider, Class TinhToan, KeyPress",
                Color.FromArgb(0, 120, 215),
                (s, e) => new FrmBaiMau01_TinhToan().ShowDialog()
            );

            // Card 2: Bài Mẫu 2
            Button btnMau2 = CreateMenuButton(
                "2. Bài Mẫu 2: Định Dạng Font & Màu",
                "Đổi màu sắc (Color) và kiểu chữ (FontStyle) cho Label",
                Color.FromArgb(111, 66, 193),
                (s, e) => new FrmBaiMau02_DinhDangFont().ShowDialog()
            );

            // Card 3: Bài Tại Lớp 1
            Button btnTaiLop1 = CreateMenuButton(
                "3. Bài Tại Lớp 1: Phương Trình Bậc 1-2",
                "Giải PT Bậc 1 & 2, Class PhuongTrinhBacHai, Dynamic UI",
                Color.FromArgb(220, 53, 69),
                (s, e) => new FrmBaiTap01_GiaiPhuongTrinh().ShowDialog()
            );

            // Card 4: Bài Tại Lớp 2
            Button btnTaiLop2 = CreateMenuButton(
                "4. Bài Tại Lớp 2: Mảng Số Nguyên",
                "Sắp xếp, Tìm kiếm, Thêm/Xóa, Tổng mảng/chẵn/lẻ, Max/Min, Thay thế",
                Color.FromArgb(40, 167, 69),
                (s, e) => new FrmBaiTap02_MangSoNguyen().ShowDialog()
            );

            // Card 5: Bài Nâng Cao
            Button btnNangCao = CreateMenuButton(
                "5. Bài Nâng Cao: Cafe Sinh Viên",
                "Thu tiền đồ uống, thức ăn, Giảm giá Sinh viên 20%, Thống kê ngày",
                Color.FromArgb(253, 126, 20),
                (s, e) => new FrmBaiTapNangCao_CafeSinhVien().ShowDialog()
            );

            // Card 6: Bài Về Nhà
            Button btnVeNha = CreateMenuButton(
                "6. Bài Về Nhà: KS Thanh Thanh",
                "Quản lý trả phòng khách sạn (Loại phòng, Tiện nghi, Dịch vụ, Tổng kết)",
                Color.FromArgb(23, 162, 184),
                (s, e) => new FrmBaiTapVeNha_KhachSanThanhThanh().ShowDialog()
            );

            tblLayout.Controls.Add(btnMau1, 0, 0);
            tblLayout.Controls.Add(btnMau2, 1, 0);
            tblLayout.Controls.Add(btnTaiLop1, 0, 1);
            tblLayout.Controls.Add(btnTaiLop2, 1, 1);
            tblLayout.Controls.Add(btnNangCao, 0, 2);
            tblLayout.Controls.Add(btnVeNha, 1, 2);

            btnExit = new Button
            {
                Text = "Thoát Ứng Dụng",
                Location = new Point(330, 540),
                Size = new Size(180, 42),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { tblLayout, lblSubtitle, lblTitle, btnExit });
            this.FormClosing += MainForm_FormClosing;
        }

        private Button CreateMenuButton(string title, string desc, Color themeColor, EventHandler onClick)
        {
            var btn = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                BackColor = Color.White,
                ForeColor = themeColor,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.TopLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Text = $"{title}\n\n  • {desc}",
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = themeColor;
            btn.FlatAppearance.BorderSize = 2;
            btn.Click += onClick;
            return btn;
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi ứng dụng Thực Hành 04d?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
