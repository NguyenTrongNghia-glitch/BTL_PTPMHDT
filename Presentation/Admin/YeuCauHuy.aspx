<%@ Page Title="Yêu cầu hủy" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="YeuCauHuy.aspx.cs" Inherits="Presentation.Admin.YeuCauHuy" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Yêu cầu hủy</h1>
    <div class="box tb"><table>
        <tr><th>Mã đơn</th><th>Khách hàng</th><th>Lý do hủy</th><th>Ngày gửi</th><th>Trạng thái</th><th>Thao tác</th></tr>
        <tr><td>#103</td><td>Võ Ngọc Lan</td><td>Đổi lịch công tác</td><td>21/12/2026</td><td><span class="tag c0">Chờ duyệt</span></td><td><button type="button" class="pri">Duyệt</button> <button type="button">Từ chối</button></td></tr>
        <tr><td>#101</td><td>Nguyễn Minh Anh</td><td>Gia đình có việc</td><td>06/12/2026</td><td><span class="tag c2">Đã duyệt</span></td><td></td></tr>
    </table></div>
</asp:Content>
