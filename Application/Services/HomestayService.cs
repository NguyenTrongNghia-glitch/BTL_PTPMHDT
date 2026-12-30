
using System.Collections.Generic;
using System.Linq;
using Application.DTOs.Homestays;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class HomestayService : IHomestayService
    {
        private readonly IHomestayRepository _homestayRepository;

        public HomestayService(
            IHomestayRepository homestayRepository)
        {
            _homestayRepository = homestayRepository;
        }

        // Lấy danh sách Homestay đang hoạt động
        public List<HomestayListDto> GetAll()
        {
            var danhSach = _homestayRepository.GetAll();

            return danhSach
                .Where(x => x.TrangThai)
                .Select(x => ChuyenDoiDto(x))
                .ToList();
        }

        // Tìm kiếm và lọc Homestay
        public List<HomestayListDto> Search(
            string tuKhoa,
            int? maLoai,
            decimal? giaTu,
            decimal? giaDen)
        {
            var danhSach = _homestayRepository.GetAll();

            // Chỉ hiển thị Homestay đang hoạt động
            danhSach = danhSach
                .Where(x => x.TrangThai)
                .ToList();

            // Tìm theo tên, địa chỉ hoặc khu vực
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                danhSach = danhSach.Where(x =>
                    (x.TenHomestay != null &&
                     x.TenHomestay.IndexOf(
                         tuKhoa,
                         System.StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (x.DiaChi != null &&
                     x.DiaChi.IndexOf(
                         tuKhoa,
                         System.StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (x.KhuVuc != null &&
                     x.KhuVuc.IndexOf(
                         tuKhoa,
                         System.StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            // Lọc theo loại Homestay
            if (maLoai.HasValue)
            {
                danhSach = danhSach
                    .Where(x => x.MaLoai == maLoai.Value)
                    .ToList();
            }

            // Lọc giá tối thiểu
            if (giaTu.HasValue)
            {
                danhSach = danhSach
                    .Where(x => x.GiaMoiDem >= giaTu.Value)
                    .ToList();
            }

            // Lọc giá tối đa
            if (giaDen.HasValue)
            {
                danhSach = danhSach
                    .Where(x => x.GiaMoiDem <= giaDen.Value)
                    .ToList();
            }

            return danhSach
                .Select(x => ChuyenDoiDto(x))
                .ToList();
        }

        // Lấy chi tiết một Homestay
        public HomestayListDto GetById(int maHomestay)
        {
            var homestay =
                _homestayRepository.GetById(maHomestay);

            if (homestay == null || !homestay.TrangThai)
            {
                return null;
            }

            var dto = ChuyenDoiDto(homestay);

            // Chỉ trang chi tiết mới cần tiện nghi
            dto.TienNghis = homestay.HomestayTienNghis
                .Where(x => x.TienNghi != null)
                .Select(x => x.TienNghi.TenTienNghi)
                .OrderBy(x => x)
                .ToList();

            return dto;
        }


        public List<LoaiHomestay> GetLoaiHomestays()
        {
            return _homestayRepository.GetLoaiHomestays();
        }

        // Chuyển Entity thành DTO
        private HomestayListDto ChuyenDoiDto(Homestay entity)
        {
            if (entity == null)
            {
                return null;
            }

            var anhDaiDien = entity.HinhAnhs?
                .FirstOrDefault(x => x.AnhDaiDien)
                ?? entity.HinhAnhs?.FirstOrDefault();

            return new HomestayListDto
            {
                MaHomestay = entity.MaHomestay,

                TenHomestay = entity.TenHomestay,

                TenLoai = entity.LoaiHomestay != null
                    ? entity.LoaiHomestay.TenLoai
                    : "",

                DiaChi = entity.DiaChi,

                KhuVuc = entity.KhuVuc,

                MoTa = entity.MoTa,

                GiaMoiDem = entity.GiaMoiDem,

                SoLuongKhach = entity.SoLuongKhach,

                SoPhongNgu = entity.SoPhongNgu,

                SoPhongTam = entity.SoPhongTam,

                AnhDaiDien = anhDaiDien != null
                    ? anhDaiDien.DuongDanAnh
                    : "",

                TrangThai = entity.TrangThai
            };
        }
    }
}
