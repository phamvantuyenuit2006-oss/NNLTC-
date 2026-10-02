using System;
using System.Linq;

namespace BaiThucHanhLINQ;

/// <summary>
/// Bài 3.1: Thống kê mảng số
/// Cho mảng: int[] mangSo = { 50, 42, 12, 3, 9, 8, 1, 50, 3, 42, 85 };
/// </summary>
public static class Bai31_ThongKeSo
{
    private static readonly int[] mangSo = { 50, 42, 12, 3, 9, 8, 1, 50, 3, 42, 85 };

    public static void ChayBaiTap()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("                 BÀI 3.1: THỐNG KÊ VÀ PHÂN NHÓM MẢNG SỐ                         ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();

        Console.WriteLine($"Mảng số ban đầu: [{string.Join(", ", mangSo)}]\n");

        CauA();
        CauB();
        CauC();
        CauD();
    }

    /// <summary>
    /// a. Cho biết tổng số phần tử, số phần tử chẵn và số phần tử lẻ
    /// </summary>
    public static void CauA()
    {
        Console.WriteLine("--- Câu a: Tổng số phần tử, số phần tử chẵn, số phần tử lẻ ---");

        int tongSo = mangSo.Count();
        int soChan = mangSo.Count(n => n % 2 == 0);
        int soLe = mangSo.Count(n => n % 2 != 0);

        Console.WriteLine($"-> Tổng số phần tử : {tongSo}");
        Console.WriteLine($"-> Số phần tử chẵn : {soChan}");
        Console.WriteLine($"-> Số phần tử lẻ   : {soLe}\n");
    }

    /// <summary>
    /// b. Tính tổng các giá trị, giá trị lớn nhất và giá trị nhỏ nhất
    /// </summary>
    public static void CauB()
    {
        Console.WriteLine("--- Câu b: Tổng giá trị, GTLN và GTNN ---");

        int tongGiaTri = mangSo.Sum();
        int max = mangSo.Max();
        int min = mangSo.Min();

        Console.WriteLine($"-> Tổng giá trị      : {tongGiaTri}");
        Console.WriteLine($"-> Giá trị lớn nhất  : {max}");
        Console.WriteLine($"-> Giá trị nhỏ nhất  : {min}\n");
    }

    /// <summary>
    /// c. Cho biết có bao nhiêu giá trị khác nhau trong mảng
    /// </summary>
    public static void CauC()
    {
        Console.WriteLine("--- Câu c: Số lượng giá trị khác nhau (Distinct) ---");

        var danhSachKhacNhau = mangSo.Distinct();
        int soLuongKhacNhau = danhSachKhacNhau.Count();

        Console.WriteLine($"-> Các giá trị phân biệt: [{string.Join(", ", danhSachKhacNhau)}]");
        Console.WriteLine($"-> Số giá trị khác nhau : {soLuongKhacNhau}\n");
    }

    /// <summary>
    /// d. Phân nhóm các phần tử theo số dư khi chia cho 5; in số dư và các phần tử thuộc từng nhóm
    /// </summary>
    public static void CauD()
    {
        Console.WriteLine("--- Câu d: Phân nhóm các phần tử theo số dư khi chia cho 5 ---");

        // [Query Syntax]
        var nhomQuery = from n in mangSo
                        group n by n % 5 into g
                        orderby g.Key
                        select g;

        // [Method Syntax]
        var nhomMethod = mangSo.GroupBy(n => n % 5).OrderBy(g => g.Key);

        Console.WriteLine("-> [Kết quả phân nhóm]:");
        foreach (var group in nhomMethod)
        {
            Console.WriteLine($"   Nhóm dư {group.Key} ({group.Count()} phần tử): [{string.Join(", ", group)}]");
        }
        Console.WriteLine();
    }
}
