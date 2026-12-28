<%@ Page Title="Homestay" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Homestay.aspx.cs" Inherits="Presentation.Admin.Homestay" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Homestay</h1>
    <div class="row"><input type="text" placeholder="Tìm kiếm..." /><button type="button" class="pri" onclick="document.getElementById('dgHomestay').showModal()">Thêm homestay</button></div>
    <div class="grid">
        <div class="box"><h3>Sea View Villa</h3><p>Villa, Thùy Vân</p><b class="n">2.500.000 đ</b><p><span class="tag c2">Đang hoạt động</span></p><button type="button" onclick="document.getElementById('dgHomestay').showModal()">Sửa</button> <button type="button">Xóa</button></div>
        <div class="box"><h3>An Nhiên Homestay</h3><p>Homestay, Bãi Sau</p><b class="n">850.000 đ</b><p><span class="tag c2">Đang hoạt động</span></p><button type="button" onclick="document.getElementById('dgHomestay').showModal()">Sửa</button> <button type="button">Xóa</button></div>
        <div class="box"><h3>Blue Ocean Apartment</h3><p>Căn hộ, Bãi Trước</p><b class="n">1.200.000 đ</b><p><span class="tag c2">Đang hoạt động</span></p><button type="button" onclick="document.getElementById('dgHomestay').showModal()">Sửa</button> <button type="button">Xóa</button></div>
        <div class="box"><h3>Pine Wooden House</h3><p>Homestay, Núi Nhỏ</p><b class="n">700.000 đ</b><p><span class="tag c2">Đang hoạt động</span></p><button type="button" onclick="document.getElementById('dgHomestay').showModal()">Sửa</button> <button type="button">Xóa</button></div>
        <div class="box"><h3>Sunset Beach Villa</h3><p>Villa, Chí Linh</p><b class="n">3.200.000 đ</b><p><span class="tag c3">Tạm ngừng</span></p><button type="button" onclick="document.getElementById('dgHomestay').showModal()">Sửa</button> <button type="button">Xóa</button></div>
    </div>
    <dialog id="dgHomestay">
        <h3>Thông tin homestay</h3>
        <label>Tên<input type="text" /></label>
        <label>Loại<select><option>Homestay</option><option>Villa</option><option>Căn hộ</option></select></label>
        <label>Địa chỉ<input type="text" /></label>
        <label>Khu vực<input type="text" /></label>
        <label>Giá mỗi đêm<input type="number" /></label>
        <label>Số khách<input type="number" /></label>
        <label>Phòng ngủ<input type="number" /></label>
        <label>Phòng tắm<input type="number" /></label>
        <label>Ảnh đại diện<input type="file" /></label>
        <label>Trạng thái<select><option>Đang hoạt động</option><option>Tạm ngừng</option></select></label>
        <p><button type="button" class="pri">Lưu</button> <button type="button" onclick="this.closest('dialog').close()">Đóng</button></p>
    </dialog>
</asp:Content>
