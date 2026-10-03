using System;
using System.Drawing;
using System.Windows.Forms;
using Buoi04_WinFormBasic2.Models;

namespace Buoi04_WinFormBasic2.Forms
{
    /// <summary>
    /// Bài tập tại lớp 1: Giải phương trình bậc nhất và phương trình bậc hai
    /// Trang 4 - 5 trong tài liệu thực hành
    /// </summary>
    public class FrmBaiTap01_GiaiPhuongTrinh : Form
    {
        private Label lblHeader;
        private GroupBox grpChon;
        private RadioButton rdoBacNhat;
        private RadioButton rdoBacHai;
        private Label lblA;
        private TextBox txtA;
        private Label lblB;
        private TextBox txtB;
        private Label lblC;
        private TextBox txtC;
        private Label lblKetQua;
        private TextBox txtKetQua;
        private Button btnGiai;
        private Button btnThoat;
        private ErrorProvider errorProvider;

        public FrmBaiTap01_GiaiPhuongTrinh()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Giải phương trình bậc 1-2";
            this.Size = new Size(520, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.FromArgb(245, 248, 250);

            errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

            lblHeader = new Label
            {
                Text = "GIẢI PHƯƠNG TRÌNH",
                Location = new Point(40, 20),
                Size = new Size(420, 35),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.Red
            };

            grpChon = new GroupBox
            {
                Text = "Bạn vui lòng chọn",
                Location = new Point(40, 65),
                Size = new Size(420, 95),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };

            rdoBacNhat = new RadioButton { Text = "Phương trình bậc nhất (ax + b = 0)", Location = new Point(25, 28), AutoSize = true, Checked = true };
            rdoBacHai = new RadioButton { Text = "Phương trình bậc hai (ax² + bx + c = 0)", Location = new Point(25, 58), AutoSize = true };

            rdoBacNhat.CheckedChanged += LoaiPhuongTrinh_CheckedChanged;
            rdoBacHai.CheckedChanged += LoaiPhuongTrinh_CheckedChanged;

            grpChon.Controls.AddRange(new Control[] { rdoBacNhat, rdoBacHai });

            // Inputs
            lblA = new Label { Text = "Nhập a", Location = new Point(40, 180), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtA = new TextBox { Location = new Point(120, 177), Width = 200 };
            txtA.TextChanged += TxtInput_TextChanged;
            txtA.KeyPress += TxtNumber_KeyPress;

            lblB = new Label { Text = "Nhập b", Location = new Point(40, 225), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtB = new TextBox { Location = new Point(120, 222), Width = 200 };
            txtB.TextChanged += TxtInput_TextChanged;
            txtB.KeyPress += TxtNumber_KeyPress;

            lblC = new Label { Text = "Nhập c", Location = new Point(40, 270), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtC = new TextBox { Location = new Point(120, 267), Width = 200, Enabled = false };
            txtC.TextChanged += TxtInput_TextChanged;
            txtC.KeyPress += TxtNumber_KeyPress;

            lblKetQua = new Label { Text = "Kết quả", Location = new Point(40, 315), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtKetQua = new TextBox { Location = new Point(120, 312), Width = 340, Height = 55, Multiline = true, ReadOnly = true, BackColor = Color.White };

            // Buttons
            btnGiai = new Button
            {
                Text = "Giải",
                Location = new Point(345, 177),
                Size = new Size(115, 60),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnGiai.FlatAppearance.BorderSize = 0;
            btnGiai.Click += BtnGiai_Click;

            btnThoat = new Button
            {
                Text = "Thoát",
                Location = new Point(345, 252),
                Size = new Size(115, 45),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblHeader, grpChon,
                lblA, txtA,
                lblB, txtB,
                lblC, txtC,
                lblKetQua, txtKetQua,
                btnGiai, btnThoat
            });

            this.FormClosing += FrmBaiTap01_FormClosing;
        }

        private void LoaiPhuongTrinh_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoBacNhat.Checked)
            {
                lblC.Enabled = false;
                txtC.Enabled = false;
                txtC.Clear();
                errorProvider.SetError(txtC, string.Empty);
            }
            else
            {
                lblC.Enabled = true;
                txtC.Enabled = true;
            }
            CheckValidInputs();
        }

        private void TxtNumber_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && (sender as TextBox)?.Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
            if (e.KeyChar == '-' && ((sender as TextBox)?.Text.IndexOf('-') > -1 || (sender as TextBox)?.SelectionStart != 0))
            {
                e.Handled = true;
            }
        }

        private void TxtInput_TextChanged(object? sender, EventArgs e)
        {
            CheckValidInputs();
        }

        private void CheckValidInputs()
        {
            bool isValid = false;

            if (rdoBacNhat.Checked)
            {
                if (double.TryParse(txtA.Text, out _) && double.TryParse(txtB.Text, out _))
                {
                    isValid = true;
                }
            }
            else
            {
                if (double.TryParse(txtA.Text, out _) && double.TryParse(txtB.Text, out _) && double.TryParse(txtC.Text, out _))
                {
                    isValid = true;
                }
            }

            btnGiai.Enabled = isValid;
        }

        private void BtnGiai_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();

            if (rdoBacNhat.Checked)
            {
                if (!double.TryParse(txtA.Text, out double a))
                {
                    errorProvider.SetError(txtA, "Số a không hợp lệ!");
                    return;
                }
                if (!double.TryParse(txtB.Text, out double b))
                {
                    errorProvider.SetError(txtB, "Số b không hợp lệ!");
                    return;
                }

                string kq = PhuongTrinhBacHai.GiaiBacNhat(a, b);
                txtKetQua.Text = kq;
            }
            else
            {
                if (!double.TryParse(txtA.Text, out double a))
                {
                    errorProvider.SetError(txtA, "Số a không hợp lệ!");
                    return;
                }
                if (!double.TryParse(txtB.Text, out double b))
                {
                    errorProvider.SetError(txtB, "Số b không hợp lệ!");
                    return;
                }
                if (!double.TryParse(txtC.Text, out double c))
                {
                    errorProvider.SetError(txtC, "Số c không hợp lệ!");
                    return;
                }

                string kq = PhuongTrinhBacHai.GiaiBacHai(a, b, c);
                txtKetQua.Text = kq;
            }

            // Sau khi giải xong, button Giải mờ đi theo đúng yêu cầu đề bài
            btnGiai.Enabled = false;
        }

        private void FrmBaiTap01_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đóng form Giải phương trình không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
