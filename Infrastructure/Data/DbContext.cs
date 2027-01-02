using System.Data.Entity;
using Domain.Entities;

namespace Infrastructure.Data
{
    public class DbContext : System.Data.Entity.DbContext
    {
        static DbContext()
        {
            Database.SetInitializer<DbContext>(null);
        }

        public DbContext()
            : base("name=HomestayBookingConnection")
        {
        }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<LoaiHomestay> LoaiHomestays { get; set; }
        public DbSet<Homestay> Homestays { get; set; }
        public DbSet<HinhAnh> HinhAnhs { get; set; }
        public DbSet<HinhAnhDuLieu> HinhAnhDuLieus { get; set; }
        public DbSet<TienNghi> TienNghis { get; set; }
        public DbSet<Homestay_TienNghi> Homestay_TienNghis { get; set; }
        public DbSet<DonDatPhong> DonDatPhongs { get; set; }
        public DbSet<ThanhToan> ThanhToans { get; set; }
        public DbSet<YeuCauHuy> YeuCauHuys { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<MaGiamGia> MaGiamGias { get; set; }
        public DbSet<KhoaPhong> KhoaPhongs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NguoiDung>().ToTable("NguoiDung");
            modelBuilder.Entity<LoaiHomestay>().ToTable("LoaiHomestay");
            modelBuilder.Entity<Homestay>().ToTable("Homestay");
            modelBuilder.Entity<HinhAnh>().ToTable("HinhAnh");
            modelBuilder.Entity<HinhAnhDuLieu>().ToTable("HinhAnhDuLieu");
            modelBuilder.Entity<TienNghi>().ToTable("TienNghi");
            modelBuilder.Entity<Homestay_TienNghi>().ToTable("Homestay_TienNghi");
            modelBuilder.Entity<DonDatPhong>().ToTable("DonDatPhong");
            modelBuilder.Entity<ThanhToan>().ToTable("ThanhToan");
            modelBuilder.Entity<YeuCauHuy>().ToTable("YeuCauHuy");
            modelBuilder.Entity<DanhGia>().ToTable("DanhGia");

            modelBuilder.Entity<MaGiamGia>().ToTable("MaGiamGia");
            modelBuilder.Entity<KhoaPhong>().ToTable("KhoaPhong");

            modelBuilder.Entity<Homestay_TienNghi>()
                .HasKey(x => new { x.MaHomestay, x.MaTienNghi });

            modelBuilder.Entity<Homestay>()
                .HasRequired(x => x.LoaiHomestay)
                .WithMany(x => x.Homestays)
                .HasForeignKey(x => x.MaLoai);

            modelBuilder.Entity<HinhAnh>()
                .HasRequired(x => x.Homestay)
                .WithMany(x => x.HinhAnhs)
                .HasForeignKey(x => x.MaHomestay);

            modelBuilder.Entity<Homestay_TienNghi>()
                .HasRequired(x => x.Homestay)
                .WithMany(x => x.HomestayTienNghis)
                .HasForeignKey(x => x.MaHomestay);

            modelBuilder.Entity<Homestay_TienNghi>()
                .HasRequired(x => x.TienNghi)
                .WithMany(x => x.HomestayTienNghis)
                .HasForeignKey(x => x.MaTienNghi);

            modelBuilder.Entity<DonDatPhong>()
                .HasRequired(x => x.NguoiDung)
                .WithMany(x => x.DonDatPhongs)
                .HasForeignKey(x => x.MaNguoiDung);

            modelBuilder.Entity<DonDatPhong>()
                .HasRequired(x => x.Homestay)
                .WithMany(x => x.DonDatPhongs)
                .HasForeignKey(x => x.MaHomestay);

            modelBuilder.Entity<DonDatPhong>()
                .HasOptional(x => x.ThanhToan)
                .WithRequired(x => x.DonDatPhong);

            modelBuilder.Entity<YeuCauHuy>()
                .HasRequired(x => x.DonDatPhong)
                .WithMany(x => x.YeuCauHuys)
                .HasForeignKey(x => x.MaDonDatPhong);

            modelBuilder.Entity<DanhGia>()
                .HasRequired(x => x.NguoiDung)
                .WithMany(x => x.DanhGias)
                .HasForeignKey(x => x.MaNguoiDung);

            modelBuilder.Entity<DanhGia>()
                .HasRequired(x => x.Homestay)
                .WithMany(x => x.DanhGias)
                .HasForeignKey(x => x.MaHomestay);

            modelBuilder.Entity<Homestay>()
                .Property(x => x.GiaMoiDem)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DonDatPhong>()
                .Property(x => x.TongTien)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ThanhToan>()
                .Property(x => x.SoTien)
                .HasPrecision(18, 2);
        }
    }
}