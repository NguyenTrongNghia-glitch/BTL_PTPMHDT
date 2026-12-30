
using System.Collections.Generic;
using Application.DTOs.Homestays;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IHomestayService
    {
        List<HomestayListDto> GetAll();

        List<HomestayListDto> Search(
            string tuKhoa,
            int? maLoai,
            decimal? giaTu,
            decimal? giaDen
        );

        HomestayListDto GetById(int maHomestay);

        List<LoaiHomestay> GetLoaiHomestays();
    }
}
