using System;
using System.Linq;

namespace BaiThucHanhLINQ;

/// <summary>
/// Bài 3.2: Thống kê mảng chuỗi
/// Cho mảng: string[] monAn = { "Bún bò Huế", "Hủ tiếu heo", "Bánh canh", "Bánh mì",
///  "Nước Cà phê", "Mì quảng", "Cơm tấm", "Nước Chanh dây", "Mì xào",
///  "Bún riêu", "Bánh cuốn", "Mì gói", "Bún chả", "Hủ tiếu Nam vang" };
/// </summary>
public static class Bai32_ThongKeChuoi
{
    private static readonly string[] monAn = {
        "Bún bò Huế", "Hủ tiếu heo", "Bánh canh", "Bánh mì",
        "Nước Cà phê", "Mì quảng", "Cơm tấm", "Nước Chanh dây", "Mì xào",
        "Bún riêu", "Bánh cuốn", "Mì gói", "Bún chả", "Hủ tiếu Nam vang"
    };

    public static void ChayBaiTap()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("                BÀI 3.2: THỐNG KÊ VÀ PHÂN NHÓM MẢNG CHUỖI                       ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();

        Console.WriteLine($"Danh sách món ăn ban đầu:\n  {string.Join("\n  ", monAn)}\n");

        CauA();
        CauB();
        CauC();
    }

    /// <summary>
    /// a. Tìm các phần tử có chiều dài ngắn nhất và dài nhất
    /// </summary>
    public static void CauA()
    {
        Console.WriteLine("--- Câu a: Phần tử có chiều dài ngắn nhất và dài nhất ---");

        int minLen = monAn.Min(s => s.Length);
        int maxLen = monAn.Max(s => s.Length);

        var nganNhat = monAn.Where(s => s.Length == minLen);
        var daiNhat = monAn.Where(s => s.Length == maxLen);

        Console.WriteLine($"-> Chiều dài ngắn nhất ({minLen} ký tự): [{string.Join(", ", nganNhat)}]");
        Console.WriteLine($"-> Chiều dài dài nhất  ({maxLen} ký tự): [{string.Join(", ", daiNhat)}]\n");
    }

    /// <summary>
    /// b. Phân nhóm theo từ đầu tiên của tên món và liệt kê các phần tử trong từng nhóm
    /// </summary>
    public static void CauB()
    {
        Console.WriteLine("--- Câu b: Phân nhóm theo từ đầu tiên của tên món ---");

        // [Query Syntax]
        var nhomQuery = from s in monAn
                        let tuDau = s.Trim().Split(' ')[0]
                        group s by tuDau into g
                        orderby g.Key
                        select g;

        // [Method Syntax]
        var nhomMethod = monAn.GroupBy(s => s.Trim().Split(' ')[0])
                              .OrderBy(g => g.Key);

        Console.WriteLine("-> [Kết quả phân nhóm theo từ đầu]:");
        foreach (var group in nhomMethod)
        {
            Console.WriteLine($"   * Nhóm [{group.Key}] ({group.Count()} món): {string.Join(", ", group)}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// c. Đếm số phần tử có từ đầu tiên là “Bánh”
    /// </summary>
    public static void CauC()
    {
        Console.WriteLine("--- Câu c: Đếm số phần tử có từ đầu tiên là 'Bánh' ---");

        // [Query Syntax]
        var countQuery = (from s in monAn
                          where s.Trim().Split(' ')[0] == "Bánh"
                          select s).Count();

        // [Method Syntax]
        int countMethod = monAn.Count(s => s.Trim().Split(' ')[0] == "Bánh");

        Console.WriteLine($"-> [Query Syntax] : {countQuery} món");
        Console.WriteLine($"-> [Method Syntax]: {countMethod} món\n");
    }
}
