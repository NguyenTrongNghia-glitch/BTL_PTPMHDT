using System;
using System.Collections.Generic;
using Application.DTOs.Admin;

namespace Application.Interfaces.Services
{
    public interface IQuanTriDonService
    {
        List<DonAdminDto> LayDanhSach(
            string tuKhoa,
            string trangThai,
            DateTime? tuNgay,
            DateTime? denNgay);

        DonAdminDto LayChiTiet(int maDon);

        string XacNhan(int maDon);

        string TuChoi(int maDon);

        string HuyDon(int maDon);

        string DanhDauHoanThanh(int maDon);

        string GhiNhanDaThanhToan(int maDon);
        string KhachKhongDen(int maDon);
    }
}
