using System;
using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ILichPhongRepository
    {
        List<Homestay> LayHomestay();

        // Đơn còn giữ phòng (chưa hủy, chưa bị từ chối) giao với [tu, den)
        List<DonDatPhong> LayDon(DateTime tu, DateTime den);

        List<KhoaPhong> LayKhoa(DateTime tu, DateTime den);

        // false nếu khoảng ngày đã có đơn hoặc đã khóa
        bool ThemKhoaNeuConTrong(KhoaPhong khoa);

        bool XoaKhoa(int maKhoa);
    }
}