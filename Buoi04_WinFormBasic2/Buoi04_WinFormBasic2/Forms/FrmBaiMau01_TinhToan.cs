using System;
using System.Drawing;
using System.Windows.Forms;
using Buoi04_WinFormBasic2.Models;

namespace Buoi04_WinFormBasic2.Forms
{
    /// <summary>
    /// Bài tập mẫu 1: Thiết kế giao diện thực hiện phép tính +, -, *, / của hai số
    /// Trang 1 - 3 trong tài liệu thực hành
    /// </summary>
    public class FrmBaiMau01_TinhToan : Form
    {
        private Label lblA;
        private Label lblB;
        private Label lblKetQua;
        private TextBox txtA;
        private TextBox txtB;
        private TextBox txtKetQua;
        private GroupBox grpPhepToan;
        private RadioButton rdoCong;
        private RadioButton rdoTru;
        private RadioButton rdoNhan;
        private RadioButton rdoChia;
        private Button btnTinh;
        private ErrorProvider errorProvider;

        public FrmBaiMau01_TinhToan()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Cộng trừ nhân chia Radio";
            this.Size = new Size(520, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            errorProvider = new ErrorProvider();
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            lblA = new Label { Text = "a =", Location = new Point(40, 35), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtA = new TextBox { Location = new Point(80, 32), Width = 140 };
            txtA.KeyPress += TxtNumber_KeyPress;

            lblB = new Label { Text = "b =", Location = new Point(270, 35), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtB = new TextBox { Location = new Point(310, 32), Width = 140 };
            txtB.KeyPress += TxtNumber_KeyPress;

            lblKetQua = new Label { Text = "Kết quả", Location = new Point(40, 80), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtKetQua = new TextBox { Location = new Point(140, 77), Width = 310, ReadOnly = true, BackColor = Color.White };

            grpPhepToan = new GroupBox
            {
                Text = "Phép toán",
                Location = new Point(40, 125),
                Size = new Size(410, 65)
            };

            rdoCong = new RadioButton { Text = "+", Location = new Point(40, 25), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            rdoTru = new RadioButton { Text = "-", Location = new Point(140, 25), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            rdoNhan = new RadioButton { Text = "x", Location = new Point(240, 25), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            rdoChia = new RadioButton { Text = "/", Location = new Point(340, 25), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };

            grpPhepToan.Controls.AddRange(new Control[] { rdoCong, rdoTru, rdoNhan, rdoChia });

            btnTinh = new Button
            {
                Text = "Tính",
                Location = new Point(190, 205),
                Size = new Size(110, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTinh.FlatAppearance.BorderSize = 0;
            btnTinh.Click += BtnTinh_Click;

            this.Controls.AddRange(new Control[] { lblA, txtA, lblB, txtB, lblKetQua, txtKetQua, grpPhepToan, btnTinh });
            this.FormClosing += FrmBaiMau01_FormClosing;
        }

        private void TxtNumber_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Cho phép phím điều khiển (Backspace), số, dấu âm (-) và dấu chấm (.)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != '-'))
            {
                e.Handled = true; // Chặn ký tự không phải số
            }

            // Chỉ cho phép 1 dấu chấm thập phân
            if (e.KeyChar == '.' && (sender as TextBox)?.Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }

            // Chỉ cho phép 1 dấu âm ở đầu
            if (e.KeyChar == '-' && ((sender as TextBox)?.Text.IndexOf('-') > -1 || (sender as TextBox)?.SelectionStart != 0))
            {
                e.Handled = true;
            }
        }

        private void BtnTinh_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();
            bool hasError = false;
            float a = 0;
            float b = 0;

            if (string.IsNullOrWhiteSpace(txtA.Text) || !float.TryParse(txtA.Text, out a))
            {
                errorProvider.SetError(txtA, "Vui lòng nhập số a hợp lệ!");
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(txtB.Text) || !float.TryParse(txtB.Text, out b))
            {
                errorProvider.SetError(txtB, "Vui lòng nhập số b hợp lệ!");
                hasError = true;
            }

            if (hasError) return;

            TinhToan dt = new TinhToan(a, b);
            string s = "Kết quả là: \n";

            if (rdoCong.Checked)
            {
                float res = dt.Cong();
                txtKetQua.Text = $"{a} + {b} = {res}";
                MessageBox.Show(s + a + " + " + b + " = " + res, "Thông báo kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (rdoTru.Checked)
            {
                float res = dt.Tru();
                txtKetQua.Text = $"{a} - {b} = {res}";
                MessageBox.Show(s + a + " - " + b + " = " + res, "Thông báo kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (rdoNhan.Checked)
            {
                float res = dt.Nhan();
                txtKetQua.Text = $"{a} * {b} = {res}";
                MessageBox.Show(s + a + " * " + b + " = " + res, "Thông báo kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (rdoChia.Checked)
            {
                if (Math.Abs(b) < 1e-9f)
                {
                    txtKetQua.Text = "Lỗi: Không thể chia cho 0!";
                    MessageBox.Show("Phép chia bị lỗi! Số b không thể bằng 0.", "Lỗi chia cho 0", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    float res = dt.Chia();
                    txtKetQua.Text = $"{a} / {b} = {res}";
                    MessageBox.Show(s + a + " / " + b + " = " + res, "Thông báo kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void FrmBaiMau01_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đóng form này không?", "Xác nhận đóng Form", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
