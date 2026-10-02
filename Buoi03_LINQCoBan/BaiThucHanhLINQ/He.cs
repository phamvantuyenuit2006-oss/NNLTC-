namespace BaiThucHanhLINQ;

/// <summary>
/// Đại diện cho đối tượng Hệ đào tạo
/// </summary>
public class He
{
    public string MaHe { get; set; } = "";
    public string TenHe { get; set; } = "";

    public override string ToString()
    {
        return $"[{MaHe,-4}] {TenHe}";
    }
}
