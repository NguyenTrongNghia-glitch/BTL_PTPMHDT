<%@ Page Title="Đơn đặt phòng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DonDatPhong.aspx.cs" Inherits="Presentation.Admin.DonDatPhong" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Đơn đặt phòng</h1>
    <div class="row"><input type="text" placeholder="Tìm kiếm..." />Từ <input type="date" /> đến <input type="date" /><button type="button" class="pri">Lọc</button><button type="button">Xóa lọc</button></div>
    <div class="row"><button type="button" class="pri">Tất cả</button><button type="button">Chờ xác nhận</button><button type="button">Đã xác nhận</button><button type="button">Đã hoàn thành</button><button type="button">Đã hủy</button></div>
    <div class="box tb"><table>
        <tr><th>Mã</th><th>Khách hàng</th><th>Homestay</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Trạng thái</th><th>Thao tác</th></tr>
        <tr><td>#105</td><td>Lê Thu Hà</td><td>Sea View Villa</td><td>22/12/2026</td><td>2.500.000 đ</td><td><span class="tag c0">Chờ xác nhận</span></td><td><button type="button" onclick="document.getElementById('dgDon').showModal()">Xem</button></td></tr>
        <tr><td>#104</td><td>Phạm Gia Huy</td><td>An Nhiên Homestay</td><td>20/12/2026</td><td>1.700.000 đ</td><td><span class="tag c0">Chờ xác nhận</span></td><td><button type="button" onclick="document.getElementById('dgDon').showModal()">Xem</button></td></tr>
        <tr><td>#103</td><td>Võ Ngọc Lan</td><td>Blue Ocean Apartment</td><td>18/12/2026</td><td>3.600.000 đ</td><td><span class="tag ">Đã xác nhận</span></td><td><button type="button" onclick="document.getElementById('dgDon').showModal()">Xem</button></td></tr>
        <tr><td>#102</td><td>Trần Quốc Bảo</td><td>Pine Wooden House</td><td>12/12/2026</td><td>1.400.000 đ</td><td><span class="tag c2">Đã hoàn thành</span></td><td><button type="button" onclick="document.getElementById('dgDon').showModal()">Xem</button></td></tr>
        <tr><td>#101</td><td>Nguyễn Minh Anh</td><td>Sunset Beach Villa</td><td>05/12/2026</td><td>6.400.000 đ</td><td><span class="tag c3">Đã hủy</span></td><td><button type="button" onclick="document.getElementById('dgDon').showModal()">Xem</button></td></tr>
    </table></div>
    <dialog id="dgDon">
        <h3>Đơn #105</h3>
        <p><b>Khách hàng:</b> Lê Thu Hà</p>
        <p><b>Homestay:</b> Sea View Villa</p>
        <p><b>Nhận / trả phòng:</b> 27/12/2026 - 28/12/2026</p>
        <p><b>Tổng tiền:</b> 2.500.000 đ</p>
        <p><b>Thanh toán:</b> QR, chờ xác nhận</p>
        <p><button type="button" class="pri">Xác nhận đơn</button> <button type="button">Ghi nhận đã thanh toán</button> <button type="button">Hủy đơn</button></p>
        <p><button type="button" onclick="this.closest('dialog').close()">Đóng</button></p>
    </dialog>
</asp:Content>
