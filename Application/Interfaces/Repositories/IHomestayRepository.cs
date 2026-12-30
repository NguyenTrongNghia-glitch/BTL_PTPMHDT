
using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IHomestayRepository
    {
        List<Homestay> GetAll();

        Homestay GetById(int maHomestay);

        List<LoaiHomestay> GetLoaiHomestays();
    }
}
