using System;
using System.Collections.Generic;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Services
{
    public class QuanTriHomestayService
    {
        private readonly IQuanTriHomestayRepository _repo;
        public QuanTriHomestayService(IQuanTriHomestayRepository repo) { _repo = repo; }

        public List<Homestay> LayTatCa() { return _repo.LayTatCa(); }
        public List<LoaiHomestay> LayLoai() { return _repo.LayLoai(); }
        public List<TienNghi> LayTienNghi() { return _repo.LayTienNghi(); }
        public Homestay Lay(int ma) { return _repo.Lay(ma); }

        // Trả về null nếu thành công, ngược lại là thông báo lỗi
        public string Luu(Homestay h, string link, byte[] anh, List<int> tienNghi)
        {
            if (string.IsNullOrWhiteSpace(h.TenHomestay) || string.IsNullOrWhiteSpace(h.DiaChi))
                return "Vui lòng nhập tên và địa chỉ.";
            if (h.TenHomestay.Length > 150 || h.DiaChi.Length > 255 || h.KhuVuc.Length > 100 || h.MoTa.Length > 2000)
                return "Nội dung nhập quá dài.";
            if (h.GiaMoiDem <= 0 || h.SoLuongKhach <= 0 || h.SoPhongNgu < 0 || h.SoPhongTam < 0)
                return "Giá, số khách hoặc số phòng không hợp lệ.";

            string loaiNoiDung = null;
            if (link != null)
            {
                Uri u;
                if (link.Length > 255 || !Uri.TryCreate(link, UriKind.Absolute, out u)
                    || (u.Scheme != "http" && u.Scheme != "https"))
                    return "Link ảnh phải bắt đầu bằng http/https và tối đa 255 ký tự.";
            }
            if (anh != null)
            {
                if (anh.Length > 2 * 1024 * 1024) return "Ảnh tối đa 2 MB.";
                if (anh.Length > 3 && anh[0] == 0xFF && anh[1] == 0xD8) loaiNoiDung = "image/jpeg";
                else if (anh.Length > 3 && anh[0] == 0x89 && anh[1] == 0x50) loaiNoiDung = "image/png";
                else return "Chỉ nhận ảnh JPG hoặc PNG.";
            }
            if (h.MaHomestay == 0 && link == null && anh == null) return "Vui lòng chọn ảnh.";

            _repo.Luu(h, link, anh, loaiNoiDung, tienNghi);
            return null;
        }

        public bool CoDonDat(int ma) { return _repo.CoDonDat(ma); }

        public string Xoa(int ma)
        {
            if (_repo.CoDonDat(ma))
                return "Homestay đã có đơn đặt nên không xóa được. Hãy vào Sửa và bỏ chọn Đang hoạt động.";
            _repo.Xoa(ma);
            return null;
        }
    }
}
