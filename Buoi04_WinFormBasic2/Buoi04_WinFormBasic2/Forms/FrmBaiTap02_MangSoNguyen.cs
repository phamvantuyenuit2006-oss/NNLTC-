using System;
using System.Drawing;
using System.Windows.Forms;
using Buoi04_WinFormBasic2.Models;

namespace Buoi04_WinFormBasic2.Forms
{
    /// <summary>
    /// Bài tập tại lớp 2: Thao tác toàn diện trên Mảng một chiều số nguyên
    /// Trang 6 trong tài liệu thực hành
    /// </summary>
    public class FrmBaiTap02_MangSoNguyen : Form
    {
        private Label lblHeader;
        private Label lblNhapMang;
        private TextBox txtNhapMang;
        private Button btnReset;
        private Label lblKetQuaMang;
        private TextBox txtKetQuaMang;
        private Button btnThoat;

        // Group Sắp Xếp
        private GroupBox grpSapXep;
        private RadioButton rdoSapXepTang;
        private RadioButton rdoSapXepGiam;
        private Button btnThucHienSapXep;

        // Group Tìm Kiếm
        private GroupBox grpTimKiem;
        private RadioButton rdoTimGiaTri;
        private RadioButton rdoTimViTri;
        private TextBox txtTimInput;
        private Label lblKetQuaTim;
        private TextBox txtKetQuaTim;
        private Button btnThucHienTim;

        // Group Xóa
        private GroupBox grpXoa;
        private RadioButton rdoXoaGiaTri;
        private RadioButton rdoXoaViTri;
        private TextBox txtXoaInput;
        private Button btnThucHienXoa;

        // Group Thêm
        private GroupBox grpThem;
        private Label lblGiaTriThem;
        private TextBox txtGiaTriThem;
        private Label lblViTriThem;
        private TextBox txtViTriThem;
        private Button btnThucHienThem;

        // Group Tổng
        private GroupBox grpTong;
        private Label lblTongMang;
        private TextBox txtTongMang;
        private Label lblTongChan;
        private TextBox txtTongChan;
        private Label lblTongLe;
        private TextBox txtTongLe;
        private Button btnTinhTong;

        // Group Max - Min
        private GroupBox grpMaxMin;
        private Label lblMax;
        private TextBox txtMax;
        private Label lblMin;
        private TextBox txtMin;
        private Button btnTimMaxMin;

        // Group Thay Thế
        private GroupBox grpThayThe;
        private RadioButton rdoThayTheGiaTri;
        private RadioButton rdoThayTheViTri;
        private TextBox txtThayTheTarget;
        private Label lblSoThayThe;
        private TextBox txtSoThayThe;
        private Button btnThucHienThayThe;

        private MangSoNguyen? mang;

        public FrmBaiTap02_MangSoNguyen()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Mảng Số Nguyên - Bài tập 2";
            this.Size = new Size(820, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.FromArgb(246, 248, 252);

            lblHeader = new Label
            {
                Text = "Mảng Số Nguyên",
                Location = new Point(20, 15),
                Size = new Size(760, 35),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };

            // Nhập mảng
            lblNhapMang = new Label { Text = "Nhập mảng :", Location = new Point(30, 65), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtNhapMang = new TextBox { Location = new Point(140, 62), Width = 490, Text = "5 6 4 7 8 9 10 5 6 3 2 1" };
            btnReset = new Button { Text = "Reset", Location = new Point(645, 60), Size = new Size(110, 32), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnReset.Click += BtnReset_Click;

            // Kết quả mảng
            lblKetQuaMang = new Label { Text = "Kết quả mảng :", Location = new Point(30, 105), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtKetQuaMang = new TextBox { Location = new Point(140, 102), Width = 490, ReadOnly = true, BackColor = Color.White };
            btnThoat = new Button { Text = "Thoát", Location = new Point(645, 100), Size = new Size(110, 32), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThoat.Click += (s, e) => this.Close();

            // 1. Group Sắp Xếp
            grpSapXep = new GroupBox { Text = "Sắp Xếp", Location = new Point(30, 150), Size = new Size(725, 65) };
            btnThucHienSapXep = new Button { Text = "Thực Hiện", Location = new Point(20, 22), Size = new Size(100, 32), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThucHienSapXep.Click += BtnSapXep_Click;
            rdoSapXepTang = new RadioButton { Text = "Sắp xếp Tăng", Location = new Point(150, 25), AutoSize = true, Checked = true };
            rdoSapXepGiam = new RadioButton { Text = "Sắp xếp Giảm", Location = new Point(320, 25), AutoSize = true };
            grpSapXep.Controls.AddRange(new Control[] { btnThucHienSapXep, rdoSapXepTang, rdoSapXepGiam });

            // 2. Group Tìm Kiếm
            grpTimKiem = new GroupBox { Text = "Tìm Kiếm", Location = new Point(30, 225), Size = new Size(350, 140) };
            rdoTimGiaTri = new RadioButton { Text = "Tìm giá trị cần tìm", Location = new Point(15, 25), AutoSize = true, Checked = true };
            rdoTimViTri = new RadioButton { Text = "Tìm vị trí cần tìm", Location = new Point(15, 55), AutoSize = true };
            txtTimInput = new TextBox { Location = new Point(190, 35), Width = 60 };
            btnThucHienTim = new Button { Text = "Tìm", Location = new Point(260, 32), Size = new Size(75, 30), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThucHienTim.Click += BtnTim_Click;
            lblKetQuaTim = new Label { Text = "Kết quả tìm :", Location = new Point(15, 95), AutoSize = true };
            txtKetQuaTim = new TextBox { Location = new Point(120, 92), Width = 215, ReadOnly = true, BackColor = Color.White };
            grpTimKiem.Controls.AddRange(new Control[] { rdoTimGiaTri, rdoTimViTri, txtTimInput, btnThucHienTim, lblKetQuaTim, txtKetQuaTim });

            // 3. Group Xóa
            grpXoa = new GroupBox { Text = "Xóa", Location = new Point(405, 225), Size = new Size(350, 140) };
            rdoXoaGiaTri = new RadioButton { Text = "Tìm giá trị cần xóa", Location = new Point(15, 25), AutoSize = true, Checked = true };
            rdoXoaViTri = new RadioButton { Text = "Tìm vị trí cần xóa", Location = new Point(15, 55), AutoSize = true };
            txtXoaInput = new TextBox { Location = new Point(190, 35), Width = 60 };
            btnThucHienXoa = new Button { Text = "Xóa", Location = new Point(260, 32), Size = new Size(75, 30), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThucHienXoa.Click += BtnXoa_Click;
            Label lblNoteXoa = new Label { Text = "(* Xóa giá trị hoặc theo chỉ mục 0-based)", Location = new Point(15, 95), ForeColor = Color.DarkGray, AutoSize = true };
            grpXoa.Controls.AddRange(new Control[] { rdoXoaGiaTri, rdoXoaViTri, txtXoaInput, btnThucHienXoa, lblNoteXoa });

            // 4. Group Thêm
            grpThem = new GroupBox { Text = "Thêm", Location = new Point(30, 375), Size = new Size(350, 130) };
            lblGiaTriThem = new Label { Text = "Giá trị cần thêm:", Location = new Point(15, 30), AutoSize = true };
            txtGiaTriThem = new TextBox { Location = new Point(140, 27), Width = 80 };
            lblViTriThem = new Label { Text = "Tại vị trí cần thêm:", Location = new Point(15, 68), AutoSize = true };
            txtViTriThem = new TextBox { Location = new Point(140, 65), Width = 80 };
            btnThucHienThem = new Button { Text = "Thêm", Location = new Point(240, 42), Size = new Size(95, 38), BackColor = Color.FromArgb(23, 162, 184), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThucHienThem.Click += BtnThem_Click;
            grpThem.Controls.AddRange(new Control[] { lblGiaTriThem, txtGiaTriThem, lblViTriThem, txtViTriThem, btnThucHienThem });

            // 5. Group Tổng
            grpTong = new GroupBox { Text = "Tổng", Location = new Point(405, 375), Size = new Size(350, 130) };
            lblTongMang = new Label { Text = "Tổng mảng:", Location = new Point(15, 25), AutoSize = true };
            txtTongMang = new TextBox { Location = new Point(100, 22), Width = 110, ReadOnly = true, BackColor = Color.White };
            lblTongChan = new Label { Text = "Tổng chẵn:", Location = new Point(15, 58), AutoSize = true };
            txtTongChan = new TextBox { Location = new Point(100, 55), Width = 110, ReadOnly = true, BackColor = Color.White };
            lblTongLe = new Label { Text = "Tổng lẻ:", Location = new Point(15, 91), AutoSize = true };
            txtTongLe = new TextBox { Location = new Point(100, 88), Width = 110, ReadOnly = true, BackColor = Color.White };
            btnTinhTong = new Button { Text = "Tổng", Location = new Point(230, 42), Size = new Size(100, 45), BackColor = Color.FromArgb(102, 16, 242), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnTinhTong.Click += BtnTinhTong_Click;
            grpTong.Controls.AddRange(new Control[] { lblTongMang, txtTongMang, lblTongChan, txtTongChan, lblTongLe, txtTongLe, btnTinhTong });

            // 6. Group Max - Min
            grpMaxMin = new GroupBox { Text = "Max - Min", Location = new Point(30, 515), Size = new Size(350, 130) };
            lblMax = new Label { Text = "Giá trị lớn nhất:", Location = new Point(15, 30), AutoSize = true };
            txtMax = new TextBox { Location = new Point(130, 27), Width = 90, ReadOnly = true, BackColor = Color.White };
            lblMin = new Label { Text = "Giá trị nhỏ nhất:", Location = new Point(15, 75), AutoSize = true };
            txtMin = new TextBox { Location = new Point(130, 72), Width = 90, ReadOnly = true, BackColor = Color.White };
            btnTimMaxMin = new Button { Text = "Tìm Max/Min", Location = new Point(235, 42), Size = new Size(100, 42), BackColor = Color.FromArgb(253, 126, 20), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnTimMaxMin.Click += BtnMaxMin_Click;
            grpMaxMin.Controls.AddRange(new Control[] { lblMax, txtMax, lblMin, txtMin, btnTimMaxMin });

            // 7. Group Thay Thế
            grpThayThe = new GroupBox { Text = "Thay Thế", Location = new Point(405, 515), Size = new Size(350, 130) };
            rdoThayTheGiaTri = new RadioButton { Text = "Giá trị cần thay thế", Location = new Point(15, 25), AutoSize = true, Checked = true };
            rdoThayTheViTri = new RadioButton { Text = "Vị trí cần thay thế", Location = new Point(15, 55), AutoSize = true };
            txtThayTheTarget = new TextBox { Location = new Point(180, 35), Width = 50 };
            lblSoThayThe = new Label { Text = "Số thay thế là:", Location = new Point(15, 90), AutoSize = true };
            txtSoThayThe = new TextBox { Location = new Point(115, 87), Width = 65 };
            btnThucHienThayThe = new Button { Text = "Thay Thế", Location = new Point(245, 50), Size = new Size(90, 40), BackColor = Color.FromArgb(32, 201, 151), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnThucHienThayThe.Click += BtnThayThe_Click;
            grpThayThe.Controls.AddRange(new Control[] { rdoThayTheGiaTri, rdoThayTheViTri, txtThayTheTarget, lblSoThayThe, txtSoThayThe, btnThucHienThayThe });

            this.Controls.AddRange(new Control[] {
                lblHeader, lblNhapMang, txtNhapMang, btnReset, lblKetQuaMang, txtKetQuaMang, btnThoat,
                grpSapXep, grpTimKiem, grpXoa, grpThem, grpTong, grpMaxMin, grpThayThe
            });

            this.FormClosing += FrmBaiTap02_FormClosing;
        }

        private bool EnsureMangLoaded()
        {
            try
            {
                mang = MangSoNguyen.Parse(txtNhapMang.Text);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nhập mảng: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void CapNhatKetQua()
        {
            if (mang != null)
            {
                txtKetQuaMang.Text = mang.ToString();
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            txtNhapMang.Text = "5 6 4 7 8 9 10 5 6 3 2 1";
            txtKetQuaMang.Clear();
            txtTimInput.Clear();
            txtKetQuaTim.Clear();
            txtXoaInput.Clear();
            txtGiaTriThem.Clear();
            txtViTriThem.Clear();
            txtTongMang.Clear();
            txtTongChan.Clear();
            txtTongLe.Clear();
            txtMax.Clear();
            txtMin.Clear();
            txtThayTheTarget.Clear();
            txtSoThayThe.Clear();
            mang = null;
        }

        private void BtnSapXep_Click(object? sender, EventArgs e)
        {
            if (!EnsureMangLoaded()) return;

            if (rdoSapXepTang.Checked)
            {
                mang!.SapXepTang();
            }
            else
            {
                mang!.SapXepGiam();
            }

            CapNhatKetQua();
        }

        private void BtnTim_Click(object? sender, EventArgs e)
        {
            if (!EnsureMangLoaded()) return;

            if (string.IsNullOrWhiteSpace(txtTimInput.Text) || !int.TryParse(txtTimInput.Text, out int inputVal))
            {
                MessageBox.Show("Vui lòng nhập số nguyên cần tìm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rdoTimGiaTri.Checked)
            {
                var indices = mang!.TimTheoGiaTri(inputVal);
                if (indices.Count > 0)
                {
                    txtKetQuaTim.Text = $"Vị trí (0-based): {string.Join(", ", indices)}";
                }
                else
                {
                    txtKetQuaTim.Text = "Không tìm thấy trong mảng!";
                }
            }
            else
            {
                try
                {
                    int val = mang!.TimTheoViTri(inputVal);
                    txtKetQuaTim.Text = $"Số tìm được là: {val}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi chỉ mục", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (!EnsureMangLoaded()) return;

            if (string.IsNullOrWhiteSpace(txtXoaInput.Text) || !int.TryParse(txtXoaInput.Text, out int inputVal))
            {
                MessageBox.Show("Vui lòng nhập giá trị hoặc vị trí cần xóa!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rdoXoaGiaTri.Checked)
            {
                int count = mang!.XoaTatCaTheoGiaTri(inputVal);
                if (count > 0)
                {
                    MessageBox.Show($"Đã xóa {count} phần tử có giá trị {inputVal}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtNhapMang.Text = mang.ToString();
                    CapNhatKetQua();
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy giá trị {inputVal} để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                try
                {
                    mang!.XoaTheoViTri(inputVal);
                    txtNhapMang.Text = mang.ToString();
                    CapNhatKetQua();
                    MessageBox.Show($"Đã xóa phần tử tại vị trí {inputVal}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi chỉ mục", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (!EnsureMangLoaded()) return;

            if (!int.TryParse(txtGiaTriThem.Text, out int val))
            {
                MessageBox.Show("Giá trị cần thêm phải là số nguyên!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtViTriThem.Text, out int pos))
            {
                MessageBox.Show("Vị trí thêm phải là số nguyên hợp lệ (0 .. " + mang!.Count + ")!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                mang!.ThemTaiViTri(pos, val);
                txtNhapMang.Text = mang.ToString();
                CapNhatKetQua();
                MessageBox.Show($"Đã thêm {val} vào vị trí {pos} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTinhTong_Click(object? sender, EventArgs e)
        {
            if (!EnsureMangLoaded()) return;

            txtTongMang.Text = mang!.TinhTongMang().ToString();
            txtTongChan.Text = mang.TinhTongChan().ToString();
            txtTongLe.Text = mang.TinhTongLe().ToString();
        }

        private void BtnMaxMin_Click(object? sender, EventArgs e)
        {
            if (!EnsureMangLoaded()) return;

            try
            {
                txtMax.Text = mang!.TimMax().ToString();
                txtMin.Text = mang.TimMin().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThayThe_Click(object? sender, EventArgs e)
        {
            if (!EnsureMangLoaded()) return;

            if (!int.TryParse(txtThayTheTarget.Text, out int target))
            {
                MessageBox.Show("Vui lòng nhập giá trị hoặc vị trí cần thay thế!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtSoThayThe.Text, out int newVal))
            {
                MessageBox.Show("Vui lòng nhập số thay thế mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rdoThayTheGiaTri.Checked)
            {
                int count = mang!.ThayTheTheoGiaTri(target, newVal);
                if (count > 0)
                {
                    txtNhapMang.Text = mang.ToString();
                    CapNhatKetQua();
                    MessageBox.Show($"Đã thay thế {count} phần tử có giá trị {target} thành {newVal}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy giá trị {target} để thay thế!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                try
                {
                    mang!.ThayTheTheoViTri(target, newVal);
                    txtNhapMang.Text = mang.ToString();
                    CapNhatKetQua();
                    MessageBox.Show($"Đã thay thế phần tử tại vị trí {target} thành {newVal}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FrmBaiTap02_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đóng form Mảng số nguyên không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
