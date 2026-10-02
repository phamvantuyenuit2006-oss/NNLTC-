using System;
using System.Linq;

namespace BaiThucHanhLINQ;

/// <summary>
/// Bài 2.1: Truy vấn mảng số nguyên
/// Cho mảng: int[] mangSo = { 50, 42, 16, 3, 9, 8, 12, 7, 24, 0 };
/// </summary>
public static class Bai21_MangSo
{
    private static readonly int[] mangSo = { 50, 42, 16, 3, 9, 8, 12, 7, 24, 0 };

    public static void ChayBaiTap()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("                   BÀI 2.1: TRUY VẤN MẢNG SỐ NGUYÊN                             ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();

        Console.WriteLine($"Mảng số ban đầu: [{string.Join(", ", mangSo)}]\n");

        CauA();
        CauB();
        CauC();
    }

    /// <summary>
    /// a. Liệt kê các phần tử chia hết cho 4 và 3 (tức chia hết cho 12)
    /// </summary>
    public static void CauA()
    {
        Console.WriteLine("--- Câu a: Các phần tử chia hết cho 4 và 3 ---");

        // [Query Syntax]
        var queryA = from n in mangSo
                     where n % 4 == 0 && n % 3 == 0
                     select n;

        // [Method Syntax]
        var methodA = mangSo.Where(n => n % 4 == 0 && n % 3 == 0);

        Console.WriteLine($"-> [Query Syntax] : {string.Join(", ", queryA)}");
        Console.WriteLine($"-> [Method Syntax]: {string.Join(", ", methodA)}\n");
    }

    /// <summary>
    /// b. Liệt kê các phần tử nhỏ hơn hoặc bằng 3
    /// </summary>
    public static void CauB()
    {
        Console.WriteLine("--- Câu b: Các phần tử nhỏ hơn hoặc bằng 3 ---");

        // [Query Syntax]
        var queryB = from n in mangSo
                     where n <= 3
                     select n;

        // [Method Syntax]
        var methodB = mangSo.Where(n => n <= 3);

        Console.WriteLine($"-> [Query Syntax] : {string.Join(", ", queryB)}");
        Console.WriteLine($"-> [Method Syntax]: {string.Join(", ", methodB)}\n");
    }

    /// <summary>
    /// c. Tạo một dãy mới: số chẵn chia đôi, số lẻ giữ nguyên giá trị
    /// Kết quả dự kiến: 25, 21, 8, 3, 9, 4, 6, 7, 12, 0
    /// </summary>
    public static void CauC()
    {
        Console.WriteLine("--- Câu c: Dãy mới (chẵn chia đôi, lẻ giữ nguyên) ---");

        // [Query Syntax]
        var queryC = from n in mangSo
                     select (n % 2 == 0 ? n / 2 : n);

        // [Method Syntax]
        var methodC = mangSo.Select(n => n % 2 == 0 ? n / 2 : n);

        Console.WriteLine($"-> [Query Syntax] : {string.Join(", ", queryC)}");
        Console.WriteLine($"-> [Method Syntax]: {string.Join(", ", methodC)}\n");
    }
}
