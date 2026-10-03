using System;
using System.Drawing;
using System.Windows.Forms;

namespace Buoi04_WinFormBasic2.Forms
{
    /// <summary>
    /// Bài tập mẫu 2: Thiết kế giao diện định dạng Font Style và Màu sắc cho Label
    /// Trang 3 - 4 trong tài liệu thực hành
    /// </summary>
    public class FrmBaiMau02_DinhDangFont : Form
    {
        private Panel pnlHeader;
        private Label lblTitle;
        private GroupBox grpFontStyle;
        private RadioButton rdoRegular;
        private RadioButton rdoBold;
        private RadioButton rdoItalic;
        private RadioButton rdoBoldItalic;
        private GroupBox grpColor;
        private RadioButton rdoAutoColor;
        private RadioButton rdoRed;
        private RadioButton rdoGreen;
        private RadioButton rdoBlue;
        private Button btnExit;

        public FrmBaiMau02_DinhDangFont()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "frmFormat - Định Dạng Font & Màu Sắc";
            this.Size = new Size(540, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            pnlHeader = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(460, 90),
                BorderStyle = BorderStyle.Fixed3D,
                BackColor = Color.White
            };

            lblTitle = new Label
            {
                Text = "Trường Đại Học Công Nghiệp Thực Phẩm\nKhoa Công Nghệ Thông Tin",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };
            pnlHeader.Controls.Add(lblTitle);

            // GroupBox Font Style
            grpFontStyle = new GroupBox
            {
                Text = "Font Style",
                Location = new Point(30, 130),
                Size = new Size(215, 170),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };

            rdoRegular = new RadioButton { Text = "Regular", Location = new Point(25, 30), AutoSize = true };
            rdoBold = new RadioButton { Text = "Bold", Location = new Point(25, 65), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            rdoItalic = new RadioButton { Text = "Italic", Location = new Point(25, 100), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Italic) };
            rdoBoldItalic = new RadioButton { Text = "Bold and Italic", Location = new Point(25, 135), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold | FontStyle.Italic) };

            rdoRegular.CheckedChanged += Style_CheckedChanged;
            rdoBold.CheckedChanged += Style_CheckedChanged;
            rdoItalic.CheckedChanged += Style_CheckedChanged;
            rdoBoldItalic.CheckedChanged += Style_CheckedChanged;

            grpFontStyle.Controls.AddRange(new Control[] { rdoRegular, rdoBold, rdoItalic, rdoBoldItalic });

            // GroupBox Color
            grpColor = new GroupBox
            {
                Text = "Color",
                Location = new Point(275, 130),
                Size = new Size(215, 170),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };

            rdoAutoColor = new RadioButton { Text = "AutoColor", Location = new Point(25, 30), AutoSize = true, ForeColor = Color.Black };
            rdoRed = new RadioButton { Text = "Red", Location = new Point(25, 65), AutoSize = true, Checked = true, ForeColor = Color.Red };
            rdoGreen = new RadioButton { Text = "Green", Location = new Point(25, 100), AutoSize = true, ForeColor = Color.Green };
            rdoBlue = new RadioButton { Text = "Blue", Location = new Point(25, 135), AutoSize = true, ForeColor = Color.Blue };

            rdoAutoColor.CheckedChanged += Color_CheckedChanged;
            rdoRed.CheckedChanged += Color_CheckedChanged;
            rdoGreen.CheckedChanged += Color_CheckedChanged;
            rdoBlue.CheckedChanged += Color_CheckedChanged;

            grpColor.Controls.AddRange(new Control[] { rdoAutoColor, rdoRed, rdoGreen, rdoBlue });

            btnExit = new Button
            {
                Text = "Exit",
                Location = new Point(380, 320),
                Size = new Size(110, 38),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { pnlHeader, grpFontStyle, grpColor, btnExit });
            this.FormClosing += FrmBaiMau02_FormClosing;

            UpdateFontAndColor();
        }

        private void Style_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateFontAndColor();
        }

        private void Color_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateFontAndColor();
        }

        private void UpdateFontAndColor()
        {
            FontStyle style = FontStyle.Regular;
            if (rdoBold.Checked) style = FontStyle.Bold;
            else if (rdoItalic.Checked) style = FontStyle.Italic;
            else if (rdoBoldItalic.Checked) style = FontStyle.Bold | FontStyle.Italic;
            else if (rdoRegular.Checked) style = FontStyle.Regular;

            lblTitle.Font = new Font(lblTitle.Font.FontFamily, 12F, style);

            if (rdoRed.Checked) lblTitle.ForeColor = Color.Red;
            else if (rdoGreen.Checked) lblTitle.ForeColor = Color.Green;
            else if (rdoBlue.Checked) lblTitle.ForeColor = Color.Blue;
            else if (rdoAutoColor.Checked) lblTitle.ForeColor = Color.Black;
        }

        private void FrmBaiMau02_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi Form định dạng font không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
