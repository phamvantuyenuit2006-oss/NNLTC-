<Query Kind="Program" />

/*
 * BÀI THỰC HÀNH 03: TRUY VẤN DỮ LIỆU VỚI LINQ CƠ BẢN
 * Sinh viên: Phạm Văn Tuyên
 * Ngôn ngữ: C# (LINQPad 6/7/8 - Language: C# Program)
 * 
 * Hướng dẫn chạy trên LINQPad:
 * 1. Tải và cài đặt LINQPad từ https://www.linqpad.net (Hỗ trợ bản Free).
 * 2. Mở LINQPad, chọn Language là "C# Program" (hoặc mở trực tiếp file .linq này).
 * 3. Nhấn F5 (hoặc nút Run màu xanh) để thực thi.
 * 4. LINQPad sử dụng phương thức mở rộng .Dump() để trực quan hóa dữ liệu thành các bảng HTML rất đẹp và trực quan.
 */

void Main()
{
	"=== BÀI THỰC HÀNH 03: LINQ CƠ BẢN ===".Dump("TIÊU ĐỀ BÀI LÀM");
	
	// 1. Bài 2.1
	Bai21();
	
	// 2. Bài 2.2
	Bai22();
	
	// 3. Bài 3.1
	Bai31();
	
	// 4. Bài 3.2
	Bai32();
	
	// 5. Bài 5.1
	Bai51();
	
	// 6. Bài 5.2
	Bai52();
	
	// 7. Bài 6.2
	Bai62();
}

#region Bài 2.1: Truy vấn mảng số nguyên
void Bai21()
{
	int[] mangSo = { 50, 42, 16, 3, 9, 8, 12, 7, 24, 0 };
	mangSo.Dump("Bài 2.1 - Mảng số nguyên ban đầu");

	// a. Liệt kê các phần tử chia hết cho 4 và 3 (chia hết cho 12)
	var cauA_Query = from n in mangSo where n % 4 == 0 && n % 3 == 0 select n;
	var cauA_Method = mangSo.Where(n => n % 4 == 0 && n % 3 == 0);
	cauA_Method.Dump("2.1.a - Các phần tử chia hết cho 4 và 3 (12, 24, 0)");

	// b. Liệt kê các phần tử nhỏ hơn hoặc bằng 3
	var cauB_Method = mangSo.Where(n => n <= 3);
	cauB_Method.Dump("2.1.b - Các phần tử nhỏ hơn hoặc bằng 3 (3, 0)");

	// c. Tạo một dãy mới: số chẵn chia đôi, số lẻ giữ nguyên giá trị
	var cauC_Method = mangSo.Select(n => n % 2 == 0 ? n / 2 : n);
	cauC_Method.Dump("2.1.c - Dãy mới: chẵn chia đôi, lẻ giữ nguyên");
}
#endregion

#region Bài 2.2: Truy vấn mảng chuỗi
void Bai22()
{
	string[] mangChuoi = {
		"đầu", "lòng", "hai", "ả", "tố", "nga",
		"Thúy", "Kiều", "là", "chị", "em", "là", "Thúy", "Vân"
	};
	mangChuoi.Dump("Bài 2.2 - Mảng chuỗi ban đầu");

	// a. Liệt kê các phần tử có 4 ký tự và sắp xếp tăng dần theo ký tự đầu tiên
	var cauA = mangChuoi.Where(s => s.Length == 4).OrderBy(s => s[0]);
	cauA.Dump("2.2.a - Phần tử 4 ký tự sắp xếp tăng theo ký tự đầu");

	// b. Biến đổi mỗi phần tử thành dạng: <chữ thường> - <CHỮ HOA>
	var cauB = mangChuoi.Select(s => $"{s.ToLower()} - {s.ToUpper()}");
	cauB.Dump("2.2.b - Biến đổi dạng <thường> - <HOA>");

	// c. Liệt kê các phần tử có chứa ký tự “u”
	var cauC = mangChuoi.Where(s => s.ToLower().Contains('u'));
	cauC.Dump("2.2.c - Phần tử có chứa ký tự 'u'");

	// d. Liệt kê các từ “Thúy Kiều Thúy Vân” bằng cách chọn các phần tử bắt đầu bằng chữ in hoa
	var cauD = mangChuoi.Where(s => !string.IsNullOrEmpty(s) && char.IsUpper(s[0]));
	cauD.Dump("2.2.d - Các phần tử bắt đầu bằng chữ in hoa");
}
#endregion

#region Bài 3.1: Thống kê mảng số
void Bai31()
{
	int[] mangSo = { 50, 42, 12, 3, 9, 8, 1, 50, 3, 42, 85 };
	mangSo.Dump("Bài 3.1 - Mảng số thống kê");

	// a. Tổng số phần tử, số phần tử chẵn và số phần tử lẻ
	new {
		TongSoPhanTu = mangSo.Count(),
		SoPhanTuChan = mangSo.Count(n => n % 2 == 0),
		SoPhanTuLe = mangSo.Count(n => n % 2 != 0)
	}.Dump("3.1.a - Thống kê số lượng phần tử");

	// b. Tính tổng các giá trị, giá trị lớn nhất và giá trị nhỏ nhất
	new {
		TongGiaTri = mangSo.Sum(),
		GiaTriLonNhat = mangSo.Max(),
		GiaTriNhoNhat = mangSo.Min()
	}.Dump("3.1.b - Tổng, Max, Min");

	// c. Cho biết có bao nhiêu giá trị khác nhau trong mảng
	new {
		CacGiaTriPhanBiet = mangSo.Distinct(),
		SoLuongKhacNhau = mangSo.Distinct().Count()
	}.Dump("3.1.c - Các giá trị Distinct");

	// d. Phân nhóm các phần tử theo số dư khi chia cho 5; in số dư và các phần tử thuộc từng nhóm
	var cauD = mangSo.GroupBy(n => n % 5)
					 .OrderBy(g => g.Key)
					 .Select(g => new { SoDu = g.Key, SoLuong = g.Count(), CacPhanTu = g.ToList() });
	cauD.Dump("3.1.d - Phân nhóm theo số dư chia cho 5");
}
#endregion

#region Bài 3.2: Thống kê mảng chuỗi
void Bai32()
{
	string[] monAn = {
		"Bún bò Huế", "Hủ tiếu heo", "Bánh canh", "Bánh mì",
		"Nước Cà phê", "Mì quảng", "Cơm tấm", "Nước Chanh dây", "Mì xào",
		"Bún riêu", "Bánh cuốn", "Mì gói", "Bún chả", "Hủ tiếu Nam vang"
	};
	monAn.Dump("Bài 3.2 - Mảng danh sách món ăn");

	// a. Tìm các phần tử có chiều dài ngắn nhất và dài nhất
	int minLen = monAn.Min(s => s.Length);
	int maxLen = monAn.Max(s => s.Length);
	new {
		DoDaiNganNhat = minLen,
		MonNganNhat = monAn.Where(s => s.Length == minLen),
		DoDaiDaiNhat = maxLen,
		MonDaiNhat = monAn.Where(s => s.Length == maxLen)
	}.Dump("3.2.a - Món ngắn nhất và dài nhất");

	// b. Phân nhóm theo từ đầu tiên của tên món và liệt kê các phần tử trong từng nhóm
	var cauB = monAn.GroupBy(s => s.Trim().Split(' ')[0])
					.OrderBy(g => g.Key)
					.Select(g => new { TuDauTien = g.Key, SoLuong = g.Count(), DanhSachMon = g.ToList() });
	cauB.Dump("3.2.b - Phân nhóm theo từ đầu tiên");

	// c. Đếm số phần tử có từ đầu tiên là “Bánh”
	int countBanh = monAn.Count(s => s.Trim().Split(' ')[0] == "Bánh");
	countBanh.Dump("3.2.c - Số phần tử có từ đầu tiên là 'Bánh'");
}
#endregion

#region Bài 5.1: Truy vấn List<MonHoc> cơ bản
void Bai51()
{
	var dsMon = DuLieu.DS_Mon();
	dsMon.Dump("Bài 5.1 - Danh sách môn học");

	// a. Liệt kê tên các môn học bắt đầu bằng “Lập trình”
	var cauA = dsMon.Where(m => m.TenMon.StartsWith("Lập trình")).Select(m => m.TenMon);
	cauA.Dump("5.1.a - Tên các môn bắt đầu bằng 'Lập trình'");

	// b. Liệt kê các môn thuộc hệ “CD”, sắp xếp số tiết giảm dần rồi mã môn tăng dần
	var cauB = dsMon.Where(m => m.He == "CD")
					.OrderByDescending(m => m.SoTiet)
					.ThenBy(m => m.MaMon);
	cauB.Dump("5.1.b - Môn hệ CD (Số tiết giảm dần, Mã môn tăng dần)");

	// c. Liệt kê các môn có tên chứa từ “web”, chỉ lấy Tên môn và Hệ
	var cauC = dsMon.Where(m => m.TenMon.ToLower().Contains("web"))
					.Select(m => new { m.TenMon, m.He });
	cauC.Dump("5.1.c - Môn có tên chứa từ 'web'");

	// d. Liệt kê các môn thuộc hệ “KTV”, sắp xếp tăng dần theo Mã môn
	var cauD = dsMon.Where(m => m.He == "KTV").OrderBy(m => m.MaMon);
	cauD.Dump("5.1.d - Môn hệ KTV sắp xếp theo Mã môn");
}
#endregion

#region Bài 5.2: Thống kê trên List<MonHoc>
void Bai52()
{
	var dsMon = DuLieu.DS_Mon();

	// a. Tổng số môn hiện có
	dsMon.Count().Dump("5.2.a - Tổng số môn hiện có");

	// b. Đếm số môn có tên bắt đầu bằng “Lập trình”
	dsMon.Count(m => m.TenMon.StartsWith("Lập trình")).Dump("5.2.b - Số môn bắt đầu bằng 'Lập trình'");

	// c. Tính tổng số tiết của hệ Kỹ thuật viên (KTV)
	dsMon.Where(m => m.He == "KTV").Sum(m => (int)m.SoTiet).Dump("5.2.c - Tổng số tiết hệ KTV");

	// d. Tổng số môn của mỗi hệ: Hệ, Tổng số môn
	var cauD = dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He)
					.Select(g => new { He = g.Key, TongSoMon = g.Count() });
	cauD.Dump("5.2.d - Tổng số môn của mỗi hệ");

	// e. Nhóm theo Số tiết; in Số tiết và Tổng số môn, sắp xếp giảm dần theo Số tiết
	var cauE = dsMon.GroupBy(m => m.SoTiet)
					.OrderByDescending(g => g.Key)
					.Select(g => new { SoTiet = g.Key, TongSoMon = g.Count() });
	cauE.Dump("5.2.e - Nhóm theo số tiết (giảm dần)");

	// f. Thông tin môn học có số tiết cao nhất
	byte maxTiet = dsMon.Max(m => m.SoTiet);
	dsMon.Where(m => m.SoTiet == maxTiet).Dump("5.2.f - Môn học có số tiết cao nhất");

	// g. Thống kê theo Hệ: tổng số môn, tổng số tiết, số tiết cao nhất, số tiết thấp nhất
	var cauG = dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He)
					.Select(g => new {
						He = g.Key,
						TongSoMon = g.Count(),
						TongSoTiet = g.Sum(x => (int)x.SoTiet),
						SoTietCaoNhat = g.Max(x => x.SoTiet),
						SoTietThapNhat = g.Min(x => x.SoTiet)
					});
	cauG.Dump("5.2.g - Thống kê chi tiết theo Hệ");

	// h. Liệt kê các môn học được phân nhóm theo Hệ
	var cauH = dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He);
	cauH.Dump("5.2.h - Danh sách môn học phân nhóm theo Hệ");

	// i. Liệt kê các môn học được phân nhóm theo Số tiết và tăng dần theo Số tiết
	var cauI = dsMon.GroupBy(m => m.SoTiet).OrderBy(g => g.Key);
	cauI.Dump("5.2.i - Danh sách môn học phân nhóm theo Số tiết (tăng dần)");

	// j. Với hệ KTV, phân nhóm theo học phần HP2, HP3, HP4, HP5; sắp xếp theo Mã môn
	var cauJ = dsMon.Where(m => m.He == "KTV")
					.GroupBy(m => m.MaMon.Contains('_') ? m.MaMon.Split('_')[0] : m.MaMon)
					.OrderBy(g => g.Key)
					.Select(g => new { HocPhan = g.Key, DanhSachMon = g.OrderBy(x => x.MaMon).ToList() });
	cauJ.Dump("5.2.j - Hệ KTV phân nhóm theo Học phần");

	// k. Phân nhóm theo Hệ, chỉ lấy các môn có Số tiết > 40; trong mỗi nhóm sắp xếp theo Mã môn
	var cauK = dsMon.Where(m => m.SoTiet > 40)
					.GroupBy(m => string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He)
					.Select(g => new { He = g.Key, DanhSachMon = g.OrderBy(x => x.MaMon).ToList() });
	cauK.Dump("5.2.k - Phân nhóm theo Hệ (Môn có Số tiết > 40)");
}
#endregion

#region Bài 6.2: Join và các toán tử tập hợp
void Bai62()
{
	var dsMon = DuLieu.DS_Mon();
	var dsHe = DuLieu.DS_He();
	
	dsHe.Dump("Danh mục Hệ");
	dsMon.Dump("Danh mục Môn học");

	// a. Dùng inner join liệt kê: Tên hệ, Mã môn, Tên môn
	var cauA = from m in dsMon
			   join h in dsHe on m.He equals h.MaHe
			   select new { TenHe = h.TenHe, MaMon = m.MaMon, TenMon = m.TenMon };
	cauA.Dump("6.2.a - Inner Join: Tên hệ, Mã môn, Tên môn");

	// b. Liệt kê cả những hệ chưa có môn học (Left Outer Join)
	var cauB = from h in dsHe
			   join m in dsMon on h.MaHe equals m.He into gMon
			   from subM in gMon.DefaultIfEmpty()
			   select new {
				   MaHe = h.MaHe,
				   TenHe = h.TenHe,
				   MaMon = subM?.MaMon ?? "(Chưa có)",
				   TenMon = subM?.TenMon ?? "(Chưa có môn học nào)"
			   };
	cauB.Dump("6.2.b - Left Outer Join (Kể cả hệ chưa có môn)");

	// c. Liệt kê cả hệ chưa có môn học và môn học chưa khai báo hệ (Full Outer Join)
	var leftJoin = from h in dsHe
				   join m in dsMon on h.MaHe equals m.He into gMon
				   from subM in gMon.DefaultIfEmpty()
				   select new {
					   MaHe = h.MaHe,
					   TenHe = h.TenHe,
					   MaMon = subM?.MaMon ?? "(Trống)",
					   TenMon = subM?.TenMon ?? "(Trống)"
				   };
	var rightJoin = from m in dsMon
					join h in dsHe on m.He equals h.MaHe into gHe
					from subH in gHe.DefaultIfEmpty()
					select new {
						MaHe = subH?.MaHe ?? "(Chưa gán)",
						TenHe = subH?.TenHe ?? "(Chưa gán hệ)",
						MaMon = m.MaMon,
						TenMon = m.TenMon
					};
	var fullOuterJoin = leftJoin.Union(rightJoin);
	fullOuterJoin.Dump("6.2.c - Full Outer Join (Cả hệ chưa có môn và môn chưa có hệ)");

	// d. Chỉ liệt kê những hệ chưa có môn học và những môn học chưa khai báo hệ
	var heChuaCoMon = dsHe.Where(h => !dsMon.Any(m => m.He == h.MaHe))
						  .Select(h => new { Loai = "Hệ chưa có môn", Ma = h.MaHe, Ten = h.TenHe });
	var monChuaCoHe = dsMon.Where(m => string.IsNullOrEmpty(m.He) || !dsHe.Any(h => h.MaHe == m.He))
						   .Select(m => new { Loai = "Môn chưa có hệ", Ma = m.MaMon, Ten = m.TenMon });
	heChuaCoMon.Union(monChuaCoHe).Dump("6.2.d - Chỉ liệt kê hệ chưa có môn và môn chưa có hệ");

	// e. Lấy 5 môn học đầu tiên có số tiết giảm dần; hiển thị Tên hệ, Mã môn, Tên môn, Số tiết
	var cauE = (from m in dsMon
				join h in dsHe on m.He equals h.MaHe into gHe
				from subH in gHe.DefaultIfEmpty()
				orderby m.SoTiet descending
				select new {
					TenHe = subH?.TenHe ?? "(Chưa có)",
					MaMon = m.MaMon,
					TenMon = m.TenMon,
					SoTiet = m.SoTiet
				}).Take(5);
	cauE.Dump("6.2.e - Top 5 môn có số tiết cao nhất");

	// f. Cho biết tổng số môn học của mỗi hệ: Mã hệ, Tên hệ, Tổng số môn
	var cauF = from h in dsHe
			   join m in dsMon on h.MaHe equals m.He into gMon
			   select new {
				   MaHe = h.MaHe,
				   TenHe = h.TenHe,
				   TongSoMon = gMon.Count()
			   };
	cauF.Dump("6.2.f - Tổng số môn học của mỗi hệ (Kể cả hệ 0 môn)");

	// g. Cho biết có bao nhiêu loại Số tiết khác nhau trong danh sách môn học
	new {
		CacLoaiSoTiet = dsMon.Select(m => m.SoTiet).Distinct().OrderBy(t => t),
		TongSoLoai = dsMon.Select(m => m.SoTiet).Distinct().Count()
	}.Dump("6.2.g - Số loại Số tiết khác nhau");

	// h. Tìm môn học đầu tiên có tên bắt đầu bằng “Lập trình”
	dsMon.FirstOrDefault(m => m.TenMon.StartsWith("Lập trình")).Dump("6.2.h - Môn học đầu tiên có tên bắt đầu bằng 'Lập trình'");

	// i. Liệt kê các môn theo từng hệ, đánh số thứ tự trong mỗi nhóm
	var cauI = dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "Chưa gán hệ" : m.He)
					.Select(g => new {
						He = g.Key,
						DanhSach = g.Select((m, idx) => new { STT = idx + 1, m.MaMon, m.TenMon, m.SoTiet })
					});
	cauI.Dump("6.2.i - Liệt kê môn theo từng hệ kèm STT");
}
#endregion

#region Model Classes & Data
public class MonHoc
{
	public string MaMon { get; set; } = "";
	public string TenMon { get; set; } = "";
	public string He { get; set; } = "";
	public byte SoTiet { get; set; }
}

public class He
{
	public string MaHe { get; set; } = "";
	public string TenHe { get; set; } = "";
}

public static class DuLieu
{
	public static List<MonHoc> DS_Mon() => new List<MonHoc>
	{
		new MonHoc { MaMon = "HP2_1", TenMon = "Nền tảng C#", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "HP2_2", TenMon = "Công nghệ ADO.NET", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "HP3_1", TenMon = "Lập trình Windows Forms", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "HP3_2", TenMon = "Xây dựng ứng dụng Windows Forms", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "HP4_1", TenMon = "Lập trình Web với HTML, CSS và JavaScript", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "HP4_2", TenMon = "Xây dựng ứng dụng Web với ASP.NET", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "HP5_1", TenMon = "Lập trình CSDL SQL Server căn bản", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "HP5_2", TenMon = "Lập trình CSDL SQL Server nâng cao", He = "KTV", SoTiet = 64 },
		new MonHoc { MaMon = "JLCB",  TenMon = "Joomla cơ bản", He = "CD", SoTiet = 72 },
		new MonHoc { MaMon = "LINQ",  TenMon = "Language-Integrated Query", He = "CD", SoTiet = 64 },
		new MonHoc { MaMon = "DAWEB", TenMon = "Đồ án thực tế Web với ASP.NET", He = "CD", SoTiet = 40 },
		new MonHoc { MaMon = "DAWIN", TenMon = "Đồ án thực tế Windows Forms", He = "CD", SoTiet = 40 },
		new MonHoc { MaMon = "CC++",  TenMon = "Lập trình hướng đối tượng với C/C++", He = "CD", SoTiet = 128 },
		new MonHoc { MaMon = "JQUE",  TenMon = "JQuery", He = "CD", SoTiet = 22 },
		new MonHoc { MaMon = "XML",   TenMon = "Công nghệ XML", He = "CD", SoTiet = 32 },
		new MonHoc { MaMon = "CRYS",  TenMon = "Crystal Report trong Visual Studio", He = "CD", SoTiet = 32 },
		new MonHoc { MaMon = "BWEB",  TenMon = "HTML, CSS và JavaScript", He = "CD", SoTiet = 32 },
		new MonHoc { MaMon = "XYZ",   TenMon = "Chưa đặt tên môn", He = "", SoTiet = 0 }
	};

	public static List<He> DS_He() => new List<He>
	{
		new He { MaHe = "KTV", TenHe = "Kỹ thuật viên" },
		new He { MaHe = "CD",  TenHe = "Chuyên đề" },
		new He { MaHe = "QT",  TenHe = "Chứng chỉ quốc tế" }
	};
}
#endregion
