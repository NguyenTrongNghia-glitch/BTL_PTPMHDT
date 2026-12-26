using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.DTOs
{
    // Cắt một danh sách thành từng trang
    public class PhanTrang<T>
    {
        public List<T> DuLieu { get; private set; }

        public int TrangHienTai { get; private set; }

        public int TongSoTrang { get; private set; }

        public int TongSoMuc { get; private set; }

        public static PhanTrang<T> Tao(
            IEnumerable<T> nguon,
            int trang,
            int soMucMoiTrang)
        {
            List<T> tatCa = (nguon ?? Enumerable.Empty<T>()).ToList();

            int tongSoTrang = Math.Max(
                1,
                (int)Math.Ceiling(tatCa.Count / (double)soMucMoiTrang));

            // Số trang ngoài phạm vi được đưa về trang hợp lệ gần nhất
            trang = Math.Min(Math.Max(trang, 1), tongSoTrang);

            return new PhanTrang<T>
            {
                DuLieu = tatCa
                    .Skip((trang - 1) * soMucMoiTrang)
                    .Take(soMucMoiTrang)
                    .ToList(),
                TrangHienTai = trang,
                TongSoTrang = tongSoTrang,
                TongSoMuc = tatCa.Count
            };
        }
    }
}
