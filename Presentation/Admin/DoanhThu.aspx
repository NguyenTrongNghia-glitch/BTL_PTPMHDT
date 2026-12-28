<%@ Page Title="Doanh thu" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DoanhThu.aspx.cs" Inherits="Presentation.Admin.DoanhThu" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Doanh thu</h1>
    <div class="box"><h3>Doanh thu 6 tháng (triệu đ)</h3><div class="bars">
        <div>22.5<i style="height:120px"></i>Tháng 7</div>
        <div>19.0<i style="height:101px"></i>Tháng 8</div>
        <div>30.0<i style="height:160px"></i>Tháng 9</div>
        <div>25.9<i style="height:138px"></i>Tháng 10</div>
        <div>21.5<i style="height:114px"></i>Tháng 11</div>
        <div>2.6<i style="height:13px"></i>Tháng 12</div>
    </div></div>
    <div class="row">Từ <input type="date" /> đến <input type="date" /><button type="button" class="pri">Lọc</button><button type="button">Xuất doanh thu</button></div>
    <div class="box">Doanh thu theo bộ lọc<b class="n">5.000.000 đ</b>2 đơn đã thanh toán</div>
    <div class="box tb"><table>
        <tr><th>Mã</th><th>Khách hàng</th><th>Homestay</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Trạng thái</th><th>Hóa đơn</th></tr>
        <tr><td>#103</td><td>Võ Ngọc Lan</td><td>Blue Ocean Apartment</td><td>18/12/2026</td><td>3.600.000 đ</td><td><span class="tag ">Đã xác nhận</span></td><td><button type="button">Xem hóa đơn</button></td></tr>
        <tr><td>#102</td><td>Trần Quốc Bảo</td><td>Pine Wooden House</td><td>12/12/2026</td><td>1.400.000 đ</td><td><span class="tag c2">Đã hoàn thành</span></td><td><button type="button">Xem hóa đơn</button></td></tr>
    </table></div>
</asp:Content>
