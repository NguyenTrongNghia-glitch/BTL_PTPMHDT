
using Application.Interfaces.Services;
using Application.Services;
using Infrastructure.Repositories;

namespace Presentation.App_Start
{
    public static class HomestayServiceFactory
    {
        public static LichPhongService CreateLichPhongService(
            out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();
            return new LichPhongService(new LichPhongRepository(context));
        }

        public static IDanhGiaService CreateDanhGiaService(
            Infrastructure.Data.DbContext context)
        {
            return new DanhGiaService(new DanhGiaRepository(context));
        }

        public static IHomestayService Create(
            out Infrastructure.Data.DbContext context)
        {
            // Khởi tạo DbContext
            context = new Infrastructure.Data.DbContext();

            // Khởi tạo Repository
            var repository =
                new HomestayRepository(context);

            // Khởi tạo Service
            IHomestayService service =
                new HomestayService(repository);

            return service;
        }
        public static Application.Interfaces.Services.IDatPhongService
    CreateDatPhongService(
        out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();

            var donDatPhongRepository =
                new Infrastructure.Repositories.DonDatPhongRepository(context);

            var homestayRepository =
                new Infrastructure.Repositories.HomestayRepository(context);

            return new Application.Services.DatPhongService(
                donDatPhongRepository,
                homestayRepository);
        }
        public static Application.Interfaces.Services.ITaiKhoanService
    CreateTaiKhoanService(
        out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();

            var repository =
                new Infrastructure.Repositories.NguoiDungRepository(context);

            return new Application.Services.TaiKhoanService(repository);
        }
        public static Application.Interfaces.Services.IThanhToanService
    CreateThanhToanService(
        out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();

            var repository =
                new Infrastructure.Repositories.ThanhToanRepository(context);

            return new Application.Services.ThanhToanService(repository);
        }

        public static Application.Interfaces.Services.IQuanTriDonService
            CreateQuanTriDonService(
                out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();

            var repository =
                new Infrastructure.Repositories.QuanTriDonRepository(context);

            return new Application.Services.QuanTriDonService(repository);
        }

        public static Application.Interfaces.Services.IQuanTriYeuCauHuyService
            CreateQuanTriYeuCauHuyService(
                out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();

            var repository =
                new Infrastructure.Repositories.QuanTriDonRepository(context);

            return new Application.Services.QuanTriYeuCauHuyService(repository);
        }
        public static Application.Services.QuanTriHomestayService
            CreateQuanTriHomestayService(out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();
            return new Application.Services.QuanTriHomestayService(
                new Infrastructure.Repositories.QuanTriHomestayRepository(context));
        }
        public static Application.Services.QuanTriTaiKhoanService
            CreateQuanTriTaiKhoanService(out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();
            return new Application.Services.QuanTriTaiKhoanService(
                new Infrastructure.Repositories.QuanTriTaiKhoanRepository(context));
        }
        public static Application.Services.MaGiamGiaService
            CreateMaGiamGiaService(out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();
            return new Application.Services.MaGiamGiaService(
                new Infrastructure.Repositories.MaGiamGiaRepository(context));
        }
        public static Application.Services.ThongKeService
             CreateThongKeService(out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();
            return new Application.Services.ThongKeService(
                new Infrastructure.Repositories.ThongKeRepository(context));
        }
        public static Application.Services.DoanhThuService
             CreateDoanhThuService(out Infrastructure.Data.DbContext context)
        {
            context = new Infrastructure.Data.DbContext();
            return new Application.Services.DoanhThuService(
                new Infrastructure.Repositories.ThongKeRepository(context));
        }
    }
}
