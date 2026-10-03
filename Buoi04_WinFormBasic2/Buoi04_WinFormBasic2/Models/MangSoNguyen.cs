using System;
using System.Collections.Generic;
using System.Linq;

namespace Buoi04_WinFormBasic2.Models
{
    /// <summary>
    /// Class MangSoNguyen quản lý mảng một chiều số nguyên với các thuật toán:
    /// Sắp xếp tăng/giảm, tìm kiếm, thêm, xóa, tính tổng (toàn mảng, chẵn, lẻ), Max/Min, thay thế.
    /// Phục vụ Bài tập tại lớp 2 (Trang 6 trong tài liệu thực hành)
    /// </summary>
    public class MangSoNguyen
    {
        private List<int> _elements;

        public List<int> Elements => _elements;
        public int Count => _elements.Count;

        public MangSoNguyen()
        {
            _elements = new List<int>();
        }

        public MangSoNguyen(IEnumerable<int> collection)
        {
            _elements = new List<int>(collection);
        }

        /// <summary>
        /// Khởi tạo mảng từ chuỗi các số cách nhau bởi khoảng trắng hoặc dấu phẩy
        /// </summary>
        public static MangSoNguyen Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Chuỗi nhập vào không được để trống!");
            }

            var delimiters = new char[] { ' ', ',', '\t', ';' };
            var tokens = input.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<int>();

            foreach (var token in tokens)
            {
                if (int.TryParse(token.Trim(), out int val))
                {
                    list.Add(val);
                }
                else
                {
                    throw new FormatException($"Giá trị '{token}' không phải là số nguyên hợp lệ!");
                }
            }

            if (list.Count == 0)
            {
                throw new ArgumentException("Không tìm thấy số nguyên nào trong chuỗi nhập!");
            }

            return new MangSoNguyen(list);
        }

        public void SapXepTang()
        {
            _elements.Sort();
        }

        public void SapXepGiam()
        {
            _elements.Sort((a, b) => b.CompareTo(a));
        }

        /// <summary>
        /// Tìm tất cả các chỉ số (0-based) chứa giá trị value
        /// </summary>
        public List<int> TimTheoGiaTri(int value)
        {
            var indices = new List<int>();
            for (int i = 0; i < _elements.Count; i++)
            {
                if (_elements[i] == value)
                {
                    indices.Add(i);
                }
            }
            return indices;
        }

        /// <summary>
        /// Lấy giá trị tại vị trí index (0-based hoặc 1-based)
        /// </summary>
        public int TimTheoViTri(int index)
        {
            if (index < 0 || index >= _elements.Count)
            {
                throw new IndexOutOfRangeException($"Vị trí {index} nằm ngoài phạm vi mảng (0 .. {_elements.Count - 1})!");
            }
            return _elements[index];
        }

        /// <summary>
        /// Xóa phần tử đầu tiên có giá trị value
        /// </summary>
        public bool XoaTheoGiaTri(int value)
        {
            return _elements.Remove(value);
        }

        /// <summary>
        /// Xóa tất cả các phần tử có giá trị value
        /// </summary>
        public int XoaTatCaTheoGiaTri(int value)
        {
            return _elements.RemoveAll(x => x == value);
        }

        /// <summary>
        /// Xóa phần tử tại vị trí index
        /// </summary>
        public void XoaTheoViTri(int index)
        {
            if (index < 0 || index >= _elements.Count)
            {
                throw new IndexOutOfRangeException($"Vị trí xóa {index} không hợp lệ!");
            }
            _elements.RemoveAt(index);
        }

        /// <summary>
        /// Thêm giá trị value vào vị trí index chỉ định
        /// </summary>
        public void ThemTaiViTri(int index, int value)
        {
            if (index < 0 || index > _elements.Count)
            {
                throw new IndexOutOfRangeException($"Vị trí thêm {index} không hợp lệ (hợp lệ: 0 .. {_elements.Count})!");
            }
            _elements.Insert(index, value);
        }

        public long TinhTongMang()
        {
            return _elements.Sum(x => (long)x);
        }

        public long TinhTongChan()
        {
            return _elements.Where(x => x % 2 == 0).Sum(x => (long)x);
        }

        public long TinhTongLe()
        {
            return _elements.Where(x => x % 2 != 0).Sum(x => (long)x);
        }

        public int TimMax()
        {
            if (_elements.Count == 0)
                throw new InvalidOperationException("Mảng rỗng!");
            return _elements.Max();
        }

        public int TimMin()
        {
            if (_elements.Count == 0)
                throw new InvalidOperationException("Mảng rỗng!");
            return _elements.Min();
        }

        /// <summary>
        /// Thay thế giá trị cũ bằng giá trị mới
        /// </summary>
        public int ThayTheTheoGiaTri(int oldValue, int newValue)
        {
            int count = 0;
            for (int i = 0; i < _elements.Count; i++)
            {
                if (_elements[i] == oldValue)
                {
                    _elements[i] = newValue;
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Thay thế phần tử tại vị trí index bằng giá trị mới
        /// </summary>
        public void ThayTheTheoViTri(int index, int newValue)
        {
            if (index < 0 || index >= _elements.Count)
            {
                throw new IndexOutOfRangeException($"Vị trí thay thế {index} không hợp lệ!");
            }
            _elements[index] = newValue;
        }

        public override string ToString()
        {
            return string.Join(" ", _elements);
        }
    }
}
