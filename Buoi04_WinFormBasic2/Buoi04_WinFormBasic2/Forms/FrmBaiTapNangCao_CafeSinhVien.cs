using System;
using System.Drawing;
using System.Windows.Forms;
using Buoi04_WinFormBasic2.Models;

namespace Buoi04_WinFormBasic2.Forms
{
    /// <summary>
    /// Bài tập nâng cao: Quản lý thu tiền cho quán Cafe Sinh Viên
    /// Trang 7 - 8 trong tài liệu thực hành
    /// </summary>
    public class FrmBaiTapNangCao_CafeSinhVien : Form
    {
        private Label lblHeader;
        private Label lblTenKhachHang;
        private TextBox txtTenKhachHang;
        private Label lblSoKhachHang;
        private TextBox txtSoKhachHang;
        private CheckBox chkSinhVien;

        // Nước uống
        private GroupBox grpNuocUong;
        private RadioButton rdoCafeDen;
        private RadioButton rdoCafeDa;
        private RadioButton rdoCafeSua;
        private RadioButton rdoCafeSuaDa;
        private RadioButton rdoCafeKem;

        // Thức ăn
        private GroupBox grpThucAn;
        private CheckBox chkBanhMyTrung;
        private CheckBox chkBanhMyCa;
        private CheckBox chkMyTomTrung;
        private CheckBox chkMyXaoBo;
        private CheckBox chkMyCay;

        // Buttons
        private Button btnTinhTien;
        private Button btnNhapLai;
        private Button btnThanhToan;
        private Button btnThoat;

        // Thống kê
        private Label lblTongKhachHang;
        private TextBox txtTongKhachHang;
        private Label lblTongTienThanhToan;
        private TextBox txtTongTienThanhToan;

        // Biến lưu trạng thái tích lũy
        private int tongSoKhachTrongNgay = 0;
        private decimal tongTienTrongNgay = 0;
        private HoaDonCafe? hoaDonHienTai;

        public FrmBaiTapNangCao_CafeSinhVien()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Thanh toán tiền - CAFE SINH VIÊN";
            this.Size = new Size(680, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.FromArgb(248, 249, 250);

            lblHeader = new Label
            {
                Text = "CAFE SINH VIÊN",
                Location = new Point(20, 15),
                Size = new Size(620, 35),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 83, 79)
            };

            // Khách hàng & Số lượng
            lblTenKhachHang = new Label { Text = "Tên khách hàng", Location = new Point(40, 65), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtTenKhachHang = new TextBox { Location = new Point(170, 62), Width = 450 };
            txtTenKhachHang.TextChanged += InputChanged;

            lblSoKhachHang = new Label { Text = "Số khách hàng", Location = new Point(40, 105), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtSoKhachHang = new TextBox { Location = new Point(170, 102), Width = 450, Text = "1" };
            txtSoKhachHang.KeyPress += TxtSoKhach_KeyPress;
            txtSoKhachHang.TextChanged += InputChanged;

            chkSinhVien = new CheckBox
            {
                Text = "Sinh viên ? (Giảm 20%)",
                Location = new Point(170, 140),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            // Nước uống
            grpNuocUong = new GroupBox { Text = "Nước uống", Location = new Point(40, 175), Size = new Size(280, 200) };
            rdoCafeDen = new RadioButton { Text = "Cafe đen (20.000đ)", Location = new Point(20, 30), AutoSize = true };
            rdoCafeDa = new RadioButton { Text = "Cafe đá (25.000đ)", Location = new Point(20, 65), AutoSize = true };
            rdoCafeSua = new RadioButton { Text = "Cafe sữa (25.000đ)", Location = new Point(20, 100), AutoSize = true };
            rdoCafeSuaDa = new RadioButton { Text = "Cafe sữa đá (30.000đ)", Location = new Point(20, 135), AutoSize = true };
            rdoCafeKem = new RadioButton { Text = "Cafe kem (35.000đ)", Location = new Point(20, 170), AutoSize = true };

            rdoCafeDen.CheckedChanged += InputChanged;
            rdoCafeDa.CheckedChanged += InputChanged;
            rdoCafeSua.CheckedChanged += InputChanged;
            rdoCafeSuaDa.CheckedChanged += InputChanged;
            rdoCafeKem.CheckedChanged += InputChanged;

            grpNuocUong.Controls.AddRange(new Control[] { rdoCafeDen, rdoCafeDa, rdoCafeSua, rdoCafeSuaDa, rdoCafeKem });

            // Thức ăn
            grpThucAn = new GroupBox { Text = "Thức ăn", Location = new Point(340, 175), Size = new Size(280, 200) };
            chkBanhMyTrung = new CheckBox { Text = "Bánh mỳ trứng (15.000đ)", Location = new Point(20, 30), AutoSize = true };
            chkBanhMyCa = new CheckBox { Text = "Bánh mỳ cá (15.000đ)", Location = new Point(20, 65), AutoSize = true };
            chkMyTomTrung = new CheckBox { Text = "Mỳ tôm trứng (20.000đ)", Location = new Point(20, 100), AutoSize = true };
            chkMyXaoBo = new CheckBox { Text = "Mỳ xào bò (30.000đ)", Location = new Point(20, 135), AutoSize = true };
            chkMyCay = new CheckBox { Text = "Mỳ cay (50.000đ)", Location = new Point(20, 170), AutoSize = true };

            chkBanhMyTrung.CheckedChanged += InputChanged;
            chkBanhMyCa.CheckedChanged += InputChanged;
            chkMyTomTrung.CheckedChanged += InputChanged;
            chkMyXaoBo.CheckedChanged += InputChanged;
            chkMyCay.CheckedChanged += InputChanged;

            grpThucAn.Controls.AddRange(new Control[] { chkBanhMyTrung, chkBanhMyCa, chkMyTomTrung, chkMyXaoBo, chkMyCay });

            // Buttons
            btnTinhTien = new Button { Text = "Tính tiền", Location = new Point(40, 395), Size = new Size(130, 42), BackColor = Color.FromArgb(0, 123, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Enabled = false, Cursor = Cursors.Hand };
            btnTinhTien.Click += BtnTinhTien_Click;

            btnNhapLai = new Button { Text = "Nhập lại", Location = new Point(190, 395), Size = new Size(130, 42), BackColor = Color.FromArgb(255, 193, 7), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Enabled = false, Cursor = Cursors.Hand };
            btnNhapLai.Click += BtnNhapLai_Click;

            btnThanhToan = new Button { Text = "Thanh toán", Location = new Point(340, 395), Size = new Size(130, 42), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Enabled = false, Cursor = Cursors.Hand };
            btnThanhToan.Click += BtnThanhToan_Click;

            btnThoat = new Button { Text = "Thoát", Location = new Point(490, 395), Size = new Size(130, 42), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnThoat.Click += (s, e) => this.Close();

            // Thống kê
            lblTongKhachHang = new Label { Text = "Tổng khách hàng", Location = new Point(40, 470), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtTongKhachHang = new TextBox { Location = new Point(220, 467), Width = 400, ReadOnly = true, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            lblTongTienThanhToan = new Label { Text = "Tổng tiền thanh toán", Location = new Point(40, 515), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtTongTienThanhToan = new TextBox { Location = new Point(220, 512), Width = 400, ReadOnly = true, BackColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.DarkBlue };

            this.Controls.AddRange(new Control[] {
                lblHeader,
                lblTenKhachHang, txtTenKhachHang,
                lblSoKhachHang, txtSoKhachHang,
                chkSinhVien,
                grpNuocUong, grpThucAn,
                btnTinhTien, btnNhapLai, btnThanhToan, btnThoat,
                lblTongKhachHang, txtTongKhachHang,
                lblTongTienThanhToan, txtTongTienThanhToan
            });

            this.Load += Frm_Load;
            this.FormClosing += Frm_FormClosing;
        }

        private void Frm_Load(object? sender, EventArgs e)
        {
            txtTenKhachHang.Focus();
            btnTinhTien.Enabled = false;
            btnNhapLai.Enabled = false;
            btnThanhToan.Enabled = false;
            txtTongKhachHang.Text = "0 người";
            txtTongTienThanhToan.Text = "0 VNĐ";
        }

        private void TxtSoKhach_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Chỉ cho nhập số
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void InputChanged(object? sender, EventArgs e)
        {
            bool hasName = !string.IsNullOrWhiteSpace(txtTenKhachHang.Text);
            bool hasValidGuestCount = int.TryParse(txtSoKhachHang.Text, out int n) && n > 0;
            bool hasDrink = rdoCafeDen.Checked || rdoCafeDa.Checked || rdoCafeSua.Checked || rdoCafeSuaDa.Checked || rdoCafeKem.Checked;
            bool hasFood = chkBanhMyTrung.Checked || chkBanhMyCa.Checked || chkMyTomTrung.Checked || chkMyXaoBo.Checked || chkMyCay.Checked;

            btnTinhTien.Enabled = hasName && hasValidGuestCount && (hasDrink || hasFood);
        }

        private void BtnTinhTien_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhachHang.Focus();
                return;
            }

            if (!int.TryParse(txtSoKhachHang.Text, out int soKhach) || soKhach <= 0)
            {
                MessageBox.Show("Số lượng khách phải là số nguyên lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoKhachHang.Focus();
                return;
            }

            hoaDonHienTai = new HoaDonCafe
            {
                TenKhachHang = txtTenKhachHang.Text.Trim(),
                SoKhachHang = soKhach,
                IsSinhVien = chkSinhVien.Checked
            };

            // Nước
            if (rdoCafeDen.Checked) { hoaDonHienTai.TenNuocUong = "Cafe đen"; hoaDonHienTai.GiaNuocUong = 20000m; }
            else if (rdoCafeDa.Checked) { hoaDonHienTai.TenNuocUong = "Cafe đá"; hoaDonHienTai.GiaNuocUong = 25000m; }
            else if (rdoCafeSua.Checked) { hoaDonHienTai.TenNuocUong = "Cafe sữa"; hoaDonHienTai.GiaNuocUong = 25000m; }
            else if (rdoCafeSuaDa.Checked) { hoaDonHienTai.TenNuocUong = "Cafe sữa đá"; hoaDonHienTai.GiaNuocUong = 30000m; }
            else if (rdoCafeKem.Checked) { hoaDonHienTai.TenNuocUong = "Cafe kem"; hoaDonHienTai.GiaNuocUong = 35000m; }

            // Thức ăn
            if (chkBanhMyTrung.Checked) hoaDonHienTai.DanhSachThucAn.Add(("Bánh mỳ trứng", 15000m));
            if (chkBanhMyCa.Checked) hoaDonHienTai.DanhSachThucAn.Add(("Bánh mỳ cá", 15000m));
            if (chkMyTomTrung.Checked) hoaDonHienTai.DanhSachThucAn.Add(("Mỳ tôm trứng", 20000m));
            if (chkMyXaoBo.Checked) hoaDonHienTai.DanhSachThucAn.Add(("Mỳ xào bò", 30000m));
            if (chkMyCay.Checked) hoaDonHienTai.DanhSachThucAn.Add(("Mỳ cay", 50000m));

            string chiTiet = hoaDonHienTai.TaoChiTietHoaDon();
            MessageBox.Show(chiTiet, "Chi tiết thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnNhapLai.Enabled = true;
            btnThanhToan.Enabled = true;
        }

        private void BtnNhapLai_Click(object? sender, EventArgs e)
        {
            txtTenKhachHang.Clear();
            txtSoKhachHang.Text = "1";
            chkSinhVien.Checked = false;

            rdoCafeDen.Checked = false;
            rdoCafeDa.Checked = false;
            rdoCafeSua.Checked = false;
            rdoCafeSuaDa.Checked = false;
            rdoCafeKem.Checked = false;

            chkBanhMyTrung.Checked = false;
            chkBanhMyCa.Checked = false;
            chkMyTomTrung.Checked = false;
            chkMyXaoBo.Checked = false;
            chkMyCay.Checked = false;

            hoaDonHienTai = null;
            btnTinhTien.Enabled = false;
            btnNhapLai.Enabled = false;
            btnThanhToan.Enabled = false;
            txtTenKhachHang.Focus();
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (hoaDonHienTai != null)
            {
                tongSoKhachTrongNgay += hoaDonHienTai.SoKhachHang;
                tongTienTrongNgay += hoaDonHienTai.ThanhTien;

                txtTongKhachHang.Text = $"{tongSoKhachTrongNgay} người";
                txtTongTienThanhToan.Text = $"{tongTienTrongNgay:N0} VNĐ";

                MessageBox.Show($"Thanh toán thành công {hoaDonHienTai.ThanhTien:N0} VNĐ cho khách hàng '{hoaDonHienTai.TenKhachHang}'!", "Thanh toán hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset form để sẵn sàng nhập khách mới
                BtnNhapLai_Click(sender, e);
            }
        }

        private void Frm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi chương trình Cafe Sinh Viên không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
