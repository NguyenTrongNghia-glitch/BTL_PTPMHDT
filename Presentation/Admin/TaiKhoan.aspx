<%@ Page Title="Tài khoản" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="TaiKhoan.aspx.cs" Inherits="Presentation.Admin.TaiKhoan" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Tài khoản</h1>
    <div class="row"><button type="button" class="pri">Khách hàng</button><button type="button">Admin</button><button type="button" onclick="document.getElementById('dgTaiKhoan').showModal()">Thêm tài khoản</button></div>
    <div class="row"><input type="text" placeholder="Tìm kiếm..." /></div>
    <div class="box tb"><table>
        <tr><th>Họ tên</th><th>Tên đăng nhập</th><th>Email</th><th>Điện thoại</th><th>Ngày tạo</th><th>Trạng thái</th><th>Thao tác</th></tr>
        <tr><td>Nguyễn Minh Anh</td><td>khach1</td><td>khach1@example.com</td><td>0900000001</td><td>01/12/2026</td><td><span class="tag c2">Đang hoạt động</span></td><td><button type="button" onclick="document.getElementById('dgTaiKhoan').showModal()">Sửa</button> <button type="button">Khóa</button></td></tr>
        <tr><td>Trần Quốc Bảo</td><td>khach2</td><td>khach2@example.com</td><td>0900000002</td><td>03/12/2026</td><td><span class="tag c2">Đang hoạt động</span></td><td><button type="button" onclick="document.getElementById('dgTaiKhoan').showModal()">Sửa</button> <button type="button">Khóa</button></td></tr>
        <tr><td>Lê Thu Hà</td><td>khach3</td><td>khach3@example.com</td><td>0900000003</td><td>10/12/2026</td><td><span class="tag c3">Tạm ngừng</span></td><td><button type="button" onclick="document.getElementById('dgTaiKhoan').showModal()">Sửa</button> <button type="button">Mở khóa</button></td></tr>
    </table></div>
    <dialog id="dgTaiKhoan">
        <h3>Thông tin tài khoản</h3>
        <label>Họ tên<input type="text" /></label>
        <label>Tên đăng nhập<input type="text" /></label>
        <label>Email<input type="email" /></label>
        <label>Điện thoại<input type="tel" /></label>
        <label>Vai trò<select><option>KhachHang</option><option>Admin</option></select></label>
        <p><button type="button" class="pri">Lưu</button> <button type="button" onclick="this.closest('dialog').close()">Đóng</button></p>
    </dialog>
</asp:Content>
