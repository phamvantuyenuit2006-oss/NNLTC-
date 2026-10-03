using System;
using System.Drawing;
using System.Windows.Forms;
using Buoi04_WinFormBasic2.Models;

namespace Buoi04_WinFormBasic2.Forms
{
    /// <summary>
    /// Bài tập về nhà: Quản lý Thanh toán tiền phòng cho Khách sạn Thanh Thanh
    /// Trang 8 - 9 trong tài liệu thực hành
    /// </summary>
    public class FrmBaiTapVeNha_KhachSanThanhThanh : Form
    {
        private Label lblHeader;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private Label lblSoNgayO;
        private TextBox txtSoNgayO;

        // Loại phòng
        private GroupBox grpLoaiPhong;
        private RadioButton rdoPhongDon;
        private RadioButton rdoPhongDoi;
        private RadioButton rdoPhongBa;

        // Tiện nghi
        private GroupBox grpTienNghi;
        private CheckBox chkTivi;
        private CheckBox chkInternet;
        private CheckBox chkMayNuocNong;

        // Dịch vụ
        private GroupBox grpDichVu;
        private CheckBox chkKaraoke;
        private CheckBox chkAnSang;

        // Khung Thanh Toán
        private Panel pnlThanhToan;
        private Button btnThanhToan;
        private Button btnNhapMoi;
        private Label lblThanhTien;
        private TextBox txtThanhTien;

        // Khung Tổng Kết
        private GroupBox grpTongKet;
        private Label lblTongSoLuotNguoi;
        private TextBox txtTongSoLuotNguoi;
        private Label lblTongSoTien;
        private TextBox txtTongSoTien;
        private Button btnTongKet;
        private Button btnThoat;

        // Dữ liệu tích lũy thống kê ngày
        private int tongLuotKhachTrongNgay = 0;
        private decimal tongDoanhThuTrongNgay = 0;
        private HoaDonKhachSan? hoaDonHienTai;

        public FrmBaiTapVeNha_KhachSanThanhThanh()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "frmDangKyKS - KHÁCH SẠN THANH THANH - TRẢ PHÒNG";
            this.Size = new Size(780, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.FromArgb(245, 248, 252);

            lblHeader = new Label
            {
                Text = "KHÁCH SẠN THANH THANH - TRẢ PHÒNG",
                Location = new Point(20, 15),
                Size = new Size(720, 35),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(219, 85, 30)
            };

            // Thông tin khách hàng
            lblHoTen = new Label { Text = "Họ và tên:", Location = new Point(30, 65), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtHoTen = new TextBox { Location = new Point(130, 62), Width = 310, Text = "Lê Quang Anh" };
            txtHoTen.TextChanged += InputChanged;

            lblDiaChi = new Label { Text = "Địa chỉ:", Location = new Point(30, 105), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtDiaChi = new TextBox { Location = new Point(130, 102), Width = 310, Text = "TP Hồ Chí Minh" };
            txtDiaChi.TextChanged += InputChanged;

            lblSoNgayO = new Label { Text = "Số ngày ở:", Location = new Point(30, 145), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtSoNgayO = new TextBox { Location = new Point(130, 142), Width = 150, Text = "3" };
            txtSoNgayO.KeyPress += TxtSoNgayO_KeyPress;
            txtSoNgayO.TextChanged += InputChanged;

            // Loại phòng
            grpLoaiPhong = new GroupBox { Text = "Loại phòng", Location = new Point(30, 185), Size = new Size(140, 160) };
            rdoPhongDon = new RadioButton { Text = "Phòng đơn", Location = new Point(15, 30), AutoSize = true, Checked = true };
            rdoPhongDoi = new RadioButton { Text = "Phòng đôi", Location = new Point(15, 70), AutoSize = true };
            rdoPhongBa = new RadioButton { Text = "Phòng ba", Location = new Point(15, 110), AutoSize = true };
            rdoPhongDon.CheckedChanged += InputChanged;
            rdoPhongDoi.CheckedChanged += InputChanged;
            rdoPhongBa.CheckedChanged += InputChanged;
            grpLoaiPhong.Controls.AddRange(new Control[] { rdoPhongDon, rdoPhongDoi, rdoPhongBa });

            // Tiện nghi
            grpTienNghi = new GroupBox { Text = "Tiện nghi", Location = new Point(185, 185), Size = new Size(140, 160) };
            chkTivi = new CheckBox { Text = "Tivi", Location = new Point(15, 30), AutoSize = true, Checked = true };
            chkInternet = new CheckBox { Text = "Internet", Location = new Point(15, 70), AutoSize = true, Checked = true };
            chkMayNuocNong = new CheckBox { Text = "Máy nước nóng", Location = new Point(15, 110), AutoSize = true, Checked = true };
            chkTivi.CheckedChanged += InputChanged;
            chkInternet.CheckedChanged += InputChanged;
            chkMayNuocNong.CheckedChanged += InputChanged;
            grpTienNghi.Controls.AddRange(new Control[] { chkTivi, chkInternet, chkMayNuocNong });

            // Dịch vụ
            grpDichVu = new GroupBox { Text = "Dịch vụ", Location = new Point(340, 185), Size = new Size(130, 160) };
            chkKaraoke = new CheckBox { Text = "Karaoke", Location = new Point(15, 45), AutoSize = true };
            chkAnSang = new CheckBox { Text = "Ăn sáng", Location = new Point(15, 95), AutoSize = true, Checked = true };
            chkKaraoke.CheckedChanged += InputChanged;
            chkAnSang.CheckedChanged += InputChanged;
            grpDichVu.Controls.AddRange(new Control[] { chkKaraoke, chkAnSang });

            // Khung Thanh Toán (Góc trên bên phải)
            pnlThanhToan = new Panel { Location = new Point(485, 60), Size = new Size(260, 115), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            btnThanhToan = new Button { Text = "Thanh toán", Location = new Point(15, 15), Size = new Size(110, 38), BackColor = Color.FromArgb(0, 123, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnThanhToan.Click += BtnThanhToan_Click;
            btnNhapMoi = new Button { Text = "Nhập mới", Location = new Point(135, 15), Size = new Size(110, 38), BackColor = Color.FromArgb(255, 193, 7), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnNhapMoi.Click += BtnNhapMoi_Click;
            lblThanhTien = new Label { Text = "Thành tiền:", Location = new Point(15, 70), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtThanhTien = new TextBox { Location = new Point(95, 67), Width = 150, ReadOnly = true, BackColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.DarkRed };
            pnlThanhToan.Controls.AddRange(new Control[] { btnThanhToan, btnNhapMoi, lblThanhTien, txtThanhTien });

            // Khung Tổng Kết (Góc dưới bên phải)
            grpTongKet = new GroupBox { Text = "Tổng Kết", Location = new Point(485, 185), Size = new Size(260, 200) };
            lblTongSoLuotNguoi = new Label { Text = "Số lượt người:", Location = new Point(15, 35), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            txtTongSoLuotNguoi = new TextBox { Location = new Point(110, 32), Width = 135, ReadOnly = true, BackColor = Color.White };
            lblTongSoTien = new Label { Text = "Tổng số tiền:", Location = new Point(15, 75), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            txtTongSoTien = new TextBox { Location = new Point(110, 72), Width = 135, ReadOnly = true, BackColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.DarkBlue };

            btnTongKet = new Button { Text = "Tổng Kết Ngày", Location = new Point(15, 115), Size = new Size(110, 38), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnTongKet.Click += BtnTongKet_Click;
            btnThoat = new Button { Text = "Thoát", Location = new Point(135, 115), Size = new Size(110, 38), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnThoat.Click += (s, e) => this.Close();

            grpTongKet.Controls.AddRange(new Control[] { lblTongSoLuotNguoi, txtTongSoLuotNguoi, lblTongSoTien, txtTongSoTien, btnTongKet, btnThoat });

            this.Controls.AddRange(new Control[] {
                lblHeader,
                lblHoTen, txtHoTen,
                lblDiaChi, txtDiaChi,
                lblSoNgayO, txtSoNgayO,
                grpLoaiPhong, grpTienNghi, grpDichVu,
                pnlThanhToan, grpTongKet
            });

            this.Load += Frm_Load;
            this.FormClosing += Frm_FormClosing;
        }

        private void Frm_Load(object? sender, EventArgs e)
        {
            txtHoTen.Focus();
            btnTongKet.Enabled = false;
            btnNhapMoi.Enabled = false;
            btnThanhToan.Enabled = true;
            txtTongSoLuotNguoi.Text = "0";
            txtTongSoTien.Text = "0 VNĐ";
            InputChanged(sender, e);
        }

        private void TxtSoNgayO_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void InputChanged(object? sender, EventArgs e)
        {
            bool hasName = !string.IsNullOrWhiteSpace(txtHoTen.Text);
            bool hasValidDays = int.TryParse(txtSoNgayO.Text, out int days) && days > 0;
            btnThanhToan.Enabled = hasName && hasValidDays;
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ và tên khách hàng không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (!int.TryParse(txtSoNgayO.Text, out int soNgay) || soNgay <= 0)
            {
                MessageBox.Show("Số ngày ở phải là số nguyên lớn hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoNgayO.Focus();
                return;
            }

            hoaDonHienTai = new HoaDonKhachSan
            {
                HoTen = txtHoTen.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                SoNgayO = soNgay,
                HasTivi = chkTivi.Checked,
                HasInternet = chkInternet.Checked,
                HasMayNuocNong = chkMayNuocNong.Checked,
                HasKaraoke = chkKaraoke.Checked,
                HasAnSang = chkAnSang.Checked
            };

            if (rdoPhongDon.Checked)
            {
                hoaDonHienTai.LoaiPhong = "Phòng đơn";
                hoaDonHienTai.DonGiaPhong = HoaDonKhachSan.GIA_PHONG_DON;
            }
            else if (rdoPhongDoi.Checked)
            {
                hoaDonHienTai.LoaiPhong = "Phòng đôi";
                hoaDonHienTai.DonGiaPhong = HoaDonKhachSan.GIA_PHONG_DOI;
            }
            else
            {
                hoaDonHienTai.LoaiPhong = "Phòng ba";
                hoaDonHienTai.DonGiaPhong = HoaDonKhachSan.GIA_PHONG_BA;
            }

            decimal thanhTien = hoaDonHienTai.ThanhTien;
            txtThanhTien.Text = $"{thanhTien:N0} VNĐ";

            // Lưu tích lũy tổng lượt khách và doanh thu trong ngày
            tongLuotKhachTrongNgay++;
            tongDoanhThuTrongNgay += thanhTien;

            MessageBox.Show(hoaDonHienTai.TaoChiTiet(), "Hóa đơn trả phòng", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnNhapMoi.Enabled = true;
            btnTongKet.Enabled = true;
        }

        private void BtnNhapMoi_Click(object? sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSoNgayO.Text = "1";
            rdoPhongDon.Checked = true;
            chkTivi.Checked = false;
            chkInternet.Checked = false;
            chkMayNuocNong.Checked = false;
            chkKaraoke.Checked = false;
            chkAnSang.Checked = false;
            txtThanhTien.Clear();

            hoaDonHienTai = null;
            btnNhapMoi.Enabled = false;
            txtHoTen.Focus();
        }

        private void BtnTongKet_Click(object? sender, EventArgs e)
        {
            txtTongSoLuotNguoi.Text = $"{tongLuotKhachTrongNgay}";
            txtTongSoTien.Text = $"{tongDoanhThuTrongNgay:N0} VNĐ";

            MessageBox.Show($"TỔNG KẾT DOANH THU TRONG NGÀY:\n- Tổng số lượt khách: {tongLuotKhachTrongNgay} lượt\n- Tổng tiền thu được: {tongDoanhThuTrongNgay:N0} VNĐ", "Tổng kết ngày", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Khởi tạo lại giá trị tích lũy theo yêu cầu đề bài
            tongLuotKhachTrongNgay = 0;
            tongDoanhThuTrongNgay = 0;
            btnTongKet.Enabled = false;
        }

        private void Frm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi chương trình Khách sạn Thanh Thanh không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
