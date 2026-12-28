using System;
using System.Collections.Generic;
using System.Linq;
using Application.Constants;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Services
{
    public class NgayThongKe
    {
        public string Ngay { get; set; }
        public decimal DoanhThu { get; set; }
        public int SoDon { get; set; }
    }

    public class TongQuan
    {
        public decimal DoanhThuThang;
        public int ChoXacNhan, HomestayHoatDong, TongHomestay;
        public List<NgayThongKe> TheoNgay;
        public List<string> TenTrangThai;
        public List<int> SoTheoTrangThai;
        public List<DonDatPhong> DonGanDay;
        public List<YeuCauHuy> YeuCauCho;
    }

    public class ThongKeService
    {
        private readonly IThongKeRepository _repo;
        public ThongKeService(IThongKeRepository repo) { _repo = repo; }

        public TongQuan LayTongQuan(DateTime homNay)
        {
            var don = _repo.LayDon();
            var nha = _repo.LayHomestay();
            // Doanh thu và số đơn cùng tính trên đơn đã thanh toán, theo ngày thanh toán
            var daTra = don.Select(d => d.ThanhToan)
                .Where(t => t != null && t.TrangThai == MaTrangThai.ThanhToanDaThanhToan && t.NgayThanhToan.HasValue)
                .ToList();
            var trangThai = new List<string> { MaTrangThai.DonDaHoanThanh, MaTrangThai.DonDaXacNhan,
                MaTrangThai.DonChoXacNhan, MaTrangThai.DonDaHuy, MaTrangThai.DonDaTuChoi };

            return new TongQuan
            {
                DoanhThuThang = daTra.Where(t => t.NgayThanhToan.Value.Year == homNay.Year
                    && t.NgayThanhToan.Value.Month == homNay.Month).Sum(t => t.SoTien),
                ChoXacNhan = don.Count(d => d.TrangThai == MaTrangThai.DonChoXacNhan),
                HomestayHoatDong = nha.Count(h => h.TrangThai),
                TongHomestay = nha.Count,
                TheoNgay = Enumerable.Range(0, 30).Select(i => homNay.Date.AddDays(i - 29)).Select(n =>
                {
                    var trongNgay = daTra.Where(t => t.NgayThanhToan.Value.Date == n).ToList();
                    return new NgayThongKe
                    {
                        Ngay = n.ToString("dd'/'MM"),
                        DoanhThu = trongNgay.Sum(t => t.SoTien),
                        SoDon = trongNgay.Count
                    };
                }).ToList(),
                TenTrangThai = trangThai,
                SoTheoTrangThai = trangThai.Select(s => don.Count(d => d.TrangThai == s)).ToList(),
                DonGanDay = don.OrderByDescending(d => d.NgayDat).Take(6).ToList(),
                YeuCauCho = _repo.LayYeuCauTheoTrangThai(MaTrangThai.YeuCauChoDuyet)
            };
        }
    }
}
