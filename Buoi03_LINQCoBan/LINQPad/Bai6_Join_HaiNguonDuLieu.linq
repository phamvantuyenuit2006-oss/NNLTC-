<Query Kind="Program" />

void Main()
{
	var dsMon = DuLieu.DS_Mon();
	var dsHe = DuLieu.DS_He();

	// 6.2.a: Inner Join
	var cauA = from m in dsMon
			   join h in dsHe on m.He equals h.MaHe
			   select new { TenHe = h.TenHe, MaMon = m.MaMon, TenMon = m.TenMon };
	cauA.Dump("6.2.a - Inner Join");

	// 6.2.b: Left Join
	var cauB = from h in dsHe
			   join m in dsMon on h.MaHe equals m.He into gMon
			   from subM in gMon.DefaultIfEmpty()
			   select new {
				   MaHe = h.MaHe,
				   TenHe = h.TenHe,
				   MaMon = subM?.MaMon ?? "(Chưa có)",
				   TenMon = subM?.TenMon ?? "(Chưa có môn)"
			   };
	cauB.Dump("6.2.b - Left Outer Join");

	// 6.2.c: Full Outer Join
	var leftJoin = from h in dsHe
				   join m in dsMon on h.MaHe equals m.He into gMon
				   from subM in gMon.DefaultIfEmpty()
				   select new { MaHe = h.MaHe, TenHe = h.TenHe, MaMon = subM?.MaMon ?? "(Trống)", TenMon = subM?.TenMon ?? "(Trống)" };
	var rightJoin = from m in dsMon
					join h in dsHe on m.He equals h.MaHe into gHe
					from subH in gHe.DefaultIfEmpty()
					select new { MaHe = subH?.MaHe ?? "(Chưa gán)", TenHe = subH?.TenHe ?? "(Chưa gán hệ)", MaMon = m.MaMon, TenMon = m.TenMon };
	leftJoin.Union(rightJoin).Dump("6.2.c - Full Outer Join");

	// 6.2.d: Chỉ hệ chưa có môn và môn chưa có hệ
	var heChuaCoMon = dsHe.Where(h => !dsMon.Any(m => m.He == h.MaHe)).Select(h => new { Loai = "Hệ chưa có môn", Ma = h.MaHe, Ten = h.TenHe });
	var monChuaCoHe = dsMon.Where(m => string.IsNullOrEmpty(m.He) || !dsHe.Any(h => h.MaHe == m.He)).Select(m => new { Loai = "Môn chưa có hệ", Ma = m.MaMon, Ten = m.TenMon });
	heChuaCoMon.Union(monChuaCoHe).Dump("6.2.d - Chỉ hệ chưa có môn và môn chưa có hệ");

	// 6.2.e: Top 5 môn có số tiết cao nhất
	(from m in dsMon
	 join h in dsHe on m.He equals h.MaHe into gHe
	 from subH in gHe.DefaultIfEmpty()
	 orderby m.SoTiet descending
	 select new { TenHe = subH?.TenHe ?? "(Chưa có)", m.MaMon, m.TenMon, m.SoTiet }).Take(5).Dump("6.2.e - Top 5 môn số tiết cao nhất");

	// 6.2.f: Tổng số môn mỗi hệ
	(from h in dsHe
	 join m in dsMon on h.MaHe equals m.He into gMon
	 select new { h.MaHe, h.TenHe, TongSoMon = gMon.Count() }).Dump("6.2.f - Tổng môn mỗi hệ");

	// 6.2.g: Số loại Số tiết khác nhau
	dsMon.Select(m => m.SoTiet).Distinct().Count().Dump("6.2.g - Số loại Số tiết");

	// 6.2.h: Môn đầu tiên bắt đầu bằng "Lập trình"
	dsMon.FirstOrDefault(m => m.TenMon.StartsWith("Lập trình")).Dump("6.2.h - Môn đầu tiên bắt đầu bằng 'Lập trình'");

	// 6.2.i: Đánh STT theo từng hệ
	dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "Chưa gán hệ" : m.He)
		 .Select(g => new {
			 He = g.Key,
			 DanhSach = g.Select((m, idx) => new { STT = idx + 1, m.MaMon, m.TenMon, m.SoTiet })
		 })
		 .Dump("6.2.i - Đánh STT theo hệ");
}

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
