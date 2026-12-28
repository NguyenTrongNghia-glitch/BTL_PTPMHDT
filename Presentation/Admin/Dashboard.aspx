<%@ Page Title="Tổng quan" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Presentation.Admin.Dashboard" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Tổng quan</h1>
    <div class="grid">
        <div class="box">Doanh thu<b class="n">121.500.000 đ</b></div>
        <div class="box">Đơn đặt phòng<b class="n">48</b></div>
        <div class="box">Người dùng<b class="n">8</b></div>
        <div class="box">Homestay đang hoạt động<b class="n">4</b></div>
    </div>
    <div class="box"><h3>Doanh thu 6 tháng (triệu đ)</h3><div class="bars">
        <div>22.5<i style="height:120px"></i>Tháng 7</div>
        <div>19.0<i style="height:101px"></i>Tháng 8</div>
        <div>30.0<i style="height:160px"></i>Tháng 9</div>
        <div>25.9<i style="height:138px"></i>Tháng 10</div>
        <div>21.5<i style="height:114px"></i>Tháng 11</div>
        <div>2.6<i style="height:13px"></i>Tháng 12</div>
    </div></div>
    <h3>Đơn đặt phòng gần đây</h3>
    <div class="box tb"><table>
        <tr><th>Mã</th><th>Khách hàng</th><th>Homestay</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Trạng thái</th></tr>
        <tr><td>#105</td><td>Lê Thu Hà</td><td>Sea View Villa</td><td>22/12/2026</td><td>2.500.000 đ</td><td><span class="tag c0">Chờ xác nhận</span></td></tr>
        <tr><td>#104</td><td>Phạm Gia Huy</td><td>An Nhiên Homestay</td><td>20/12/2026</td><td>1.700.000 đ</td><td><span class="tag c0">Chờ xác nhận</span></td></tr>
        <tr><td>#103</td><td>Võ Ngọc Lan</td><td>Blue Ocean Apartment</td><td>18/12/2026</td><td>3.600.000 đ</td><td><span class="tag ">Đã xác nhận</span></td></tr>
        <tr><td>#102</td><td>Trần Quốc Bảo</td><td>Pine Wooden House</td><td>12/12/2026</td><td>1.400.000 đ</td><td><span class="tag c2">Đã hoàn thành</span></td></tr>
        <tr><td>#101</td><td>Nguyễn Minh Anh</td><td>Sunset Beach Villa</td><td>05/12/2026</td><td>6.400.000 đ</td><td><span class="tag c3">Đã hủy</span></td></tr>
    </table></div>
</asp:Content>
