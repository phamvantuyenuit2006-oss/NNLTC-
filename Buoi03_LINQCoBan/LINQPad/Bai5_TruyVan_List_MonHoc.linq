<Query Kind="Program" />

void Main()
{
	var dsMon = DuLieu.DS_Mon();
	dsMon.Dump("Danh sách môn học");

	// 5.1.a: Bắt đầu bằng "Lập trình"
	dsMon.Where(m => m.TenMon.StartsWith("Lập trình")).Select(m => m.TenMon).Dump("5.1.a - Bắt đầu bằng 'Lập trình'");

	// 5.1.b: Hệ CD, số tiết giảm dần, mã môn tăng dần
	dsMon.Where(m => m.He == "CD").OrderByDescending(m => m.SoTiet).ThenBy(m => m.MaMon).Dump("5.1.b - Hệ CD");

	// 5.1.c: Chứa 'web', chỉ lấy Tên môn & Hệ
	dsMon.Where(m => m.TenMon.ToLower().Contains("web")).Select(m => new { m.TenMon, m.He }).Dump("5.1.c - Chứa 'web'");

	// 5.1.d: Hệ KTV, tăng dần theo Mã môn
	dsMon.Where(m => m.He == "KTV").OrderBy(m => m.MaMon).Dump("5.1.d - Hệ KTV");

	// 5.2.a: Tổng số môn
	dsMon.Count().Dump("5.2.a - Tổng số môn");

	// 5.2.b: Đếm môn "Lập trình"
	dsMon.Count(m => m.TenMon.StartsWith("Lập trình")).Dump("5.2.b - Đếm môn 'Lập trình'");

	// 5.2.c: Tổng tiết KTV
	dsMon.Where(m => m.He == "KTV").Sum(m => (int)m.SoTiet).Dump("5.2.c - Tổng tiết KTV");

	// 5.2.d: Tổng số môn mỗi hệ
	dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "(Chưa gán)" : m.He)
		 .Select(g => new { He = g.Key, TongMon = g.Count() })
		 .Dump("5.2.d - Tổng môn mỗi hệ");

	// 5.2.e: Nhóm theo số tiết giảm dần
	dsMon.GroupBy(m => m.SoTiet)
		 .OrderByDescending(g => g.Key)
		 .Select(g => new { SoTiet = g.Key, TongMon = g.Count() })
		 .Dump("5.2.e - Nhóm theo số tiết giảm dần");

	// 5.2.f: Môn có số tiết cao nhất
	byte maxTiet = dsMon.Max(m => m.SoTiet);
	dsMon.Where(m => m.SoTiet == maxTiet).Dump("5.2.f - Môn nhiều tiết nhất");

	// 5.2.g: Thống kê chi tiết theo hệ
	dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "(Chưa gán)" : m.He)
		 .Select(g => new {
			 He = g.Key,
			 TongMon = g.Count(),
			 TongTiet = g.Sum(x => (int)x.SoTiet),
			 MaxTiet = g.Max(x => x.SoTiet),
			 MinTiet = g.Min(x => x.SoTiet)
		 })
		 .Dump("5.2.g - Thống kê theo Hệ");

	// 5.2.j: Hệ KTV nhóm theo học phần
	dsMon.Where(m => m.He == "KTV")
		 .GroupBy(m => m.MaMon.Contains('_') ? m.MaMon.Split('_')[0] : m.MaMon)
		 .OrderBy(g => g.Key)
		 .Select(g => new { HocPhan = g.Key, MonHoc = g.OrderBy(x => x.MaMon).ToList() })
		 .Dump("5.2.j - Nhóm theo học phần KTV");

	// 5.2.k: Nhóm theo hệ (> 40 tiết)
	dsMon.Where(m => m.SoTiet > 40)
		 .GroupBy(m => string.IsNullOrEmpty(m.He) ? "(Chưa gán)" : m.He)
		 .Select(g => new { He = g.Key, MonHoc = g.OrderBy(x => x.MaMon).ToList() })
		 .Dump("5.2.k - Hệ có tiết > 40");
}

public class MonHoc
{
	public string MaMon { get; set; } = "";
	public string TenMon { get; set; } = "";
	public string He { get; set; } = "";
	public byte SoTiet { get; set; }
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
}
