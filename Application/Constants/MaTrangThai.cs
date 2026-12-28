namespace Application.Constants
{
    // Các giá trị này được lưu trong database, phải khớp từng chữ với dữ liệu thật.
    public static class MaTrangThai
    {
        public const string DonChoXacNhan = "Chờ xác nhận";
        public const string DonDaXacNhan = "Đã xác nhận";
        public const string DonDaHoanThanh = "Đã hoàn thành";
        public const string DonDaHuy = "Đã hủy";
        public const string DonDaTuChoi = "Đã từ chối";

        // Trạng thái thanh toán
        public const string ThanhToanChuaCo = "Chưa thanh toán";
        public const string ThanhToanChoXacNhan = "Chờ xác nhận";
        public const string ThanhToanDaThanhToan = "Đã thanh toán";
        public const string ThanhToanDaHoanTien = "Đã hoàn tiền";

        public const string PhuongThucQr = "QR";

        public const string YeuCauChoDuyet = "Chờ duyệt";
        public const string YeuCauDaDuyet = "Đã duyệt";
        public const string YeuCauDaTuChoi = "Đã từ chối";
    }
}