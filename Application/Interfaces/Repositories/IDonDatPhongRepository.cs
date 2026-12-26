using System;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IDonDatPhongRepository
    {
        bool KiemTraPhongDaDuocDat(
            int maHomestay,
            DateTime ngayNhan,
            DateTime ngayTra);

        void Them(DonDatPhong donDatPhong);
    }
}