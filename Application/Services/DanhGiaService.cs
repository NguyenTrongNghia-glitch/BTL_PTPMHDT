using System;
using System.Collections.Generic;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class DanhGiaService : IDanhGiaService
    {
        private readonly IDanhGiaRepository _repository;

        public DanhGiaService(IDanhGiaRepository repository)
        {
            _repository = repository;
        }

        public List<DanhGia> LayTheoHomestay(int maHomestay)
        {
            return _repository.LayTheoHomestay(maHomestay);
        }

        public DanhGia LayCuaNguoiDung(int maNguoiDung, int maHomestay)
        {
            return _repository.LayCuaNguoiDung(maNguoiDung, maHomestay);
        }

        public bool CoTheDanhGia(int maNguoiDung, int maHomestay)
        {
            return maNguoiDung > 0
                && _repository.DaTungLuuTru(maNguoiDung, maHomestay);
        }

        // Mỗi khách có một đánh giá cho mỗi Homestay, gửi lại là sửa
        public string GuiDanhGia(
            int maNguoiDung,
            int maHomestay,
            int soSao,
            string noiDung)
        {
            noiDung = (noiDung ?? "").Trim();

            if (!CoTheDanhGia(maNguoiDung, maHomestay))
                return "Bạn chỉ có thể đánh giá sau khi đã lưu trú tại đây.";

            if (soSao < 1 || soSao > 5)
                return "Vui lòng chọn số sao.";

            if (noiDung.Length == 0)
                return "Vui lòng nhập bình luận.";

            if (noiDung.Length > 1000)
                return "Bình luận tối đa 1000 ký tự.";

            DanhGia danhGia =
                _repository.LayCuaNguoiDung(maNguoiDung, maHomestay);

            bool laMoi = danhGia == null;

            if (laMoi)
            {
                danhGia = new DanhGia
                {
                    MaNguoiDung = maNguoiDung,
                    MaHomestay = maHomestay
                };
            }

            danhGia.SoSao = soSao;
            danhGia.NoiDung = noiDung;
            danhGia.NgayDanhGia = DateTime.Now;

            if (laMoi)
                _repository.Them(danhGia);
            else
                _repository.LuuThayDoi();

            return "Cảm ơn bạn đã đánh giá!";
        }
    }
}
