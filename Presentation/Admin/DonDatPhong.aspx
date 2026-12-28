<%@ Page Title="Đơn đặt phòng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DonDatPhong.aspx.cs" Inherits="Presentation.Admin.DonDatPhong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Đơn đặt phòng</h1>

    <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="box">
        <asp:Literal ID="litThongBao" runat="server" />
    </asp:Panel>

    <div class="row">
        <asp:TextBox ID="txtTim" runat="server" placeholder="Mã đơn, tên khách, homestay" />
        <asp:DropDownList ID="ddlTrangThai" runat="server">
            <asp:ListItem Value="" Text="Tất cả trạng thái" />
            <asp:ListItem Value="Chờ xác nhận" Text="Chờ xác nhận" />
            <asp:ListItem Value="Đã xác nhận" Text="Đã xác nhận" />
            <asp:ListItem Value="Đã hoàn thành" Text="Đã hoàn thành" />
            <asp:ListItem Value="Đã hủy" Text="Đã hủy" />
            <asp:ListItem Value="Đã từ chối" Text="Đã từ chối" />
        </asp:DropDownList>
        Ngày đặt từ
        <asp:TextBox ID="txtTuNgay" runat="server" placeholder="dd/mm/yyyy" />
        đến
        <asp:TextBox ID="txtDenNgay" runat="server" placeholder="dd/mm/yyyy" />
        <asp:Button ID="btnLoc" runat="server" Text="Lọc" CssClass="pri" OnClick="btnLoc_Click" />
        <asp:Button ID="btnXoaLoc" runat="server" Text="Xóa lọc" CausesValidation="false" OnClick="btnXoaLoc_Click" />
    </div>

    <div class="box tb">
        <table>
            <tr><th>Mã</th><th>Khách hàng</th><th>Homestay</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Thanh toán</th><th>Trạng thái</th><th>Thao tác</th></tr>
            <asp:Repeater ID="rptDon" runat="server">
                <ItemTemplate>
                    <tr>
                        <td>#<%# Eval("MaDonDatPhong") %></td>
                        <td><%# MaHoa(Eval("TenKhach")) %></td>
                        <td><%# MaHoa(Eval("TenHomestay")) %></td>
                        <td><%# DinhNgay(Eval("NgayDat")) %></td>
                        <td><%# DinhTien(Eval("TongTien")) %></td>
                        <td><%# MaHoa(Eval("TrangThaiThanhToan")) %></td>
                        <td>
                            <span class="tag <%# CssTrangThai(Eval("TrangThai")) %>"><%# MaHoa(Eval("TrangThai")) %></span>
                            <%# DauYeuCauHuy(Eval("CoYeuCauHuyChoDuyet")) %>
                        </td>
                        <td><a class="nut nut-xem" href="?ma=<%# Eval("MaDonDatPhong") %>">
                                <svg viewBox="0 0 24 24"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></svg>
                                Xem
                            </a></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>

    <asp:Panel ID="pnlKhongCo" runat="server" Visible="false">
        <p>Không có đơn đặt phòng phù hợp.</p>
    </asp:Panel>

    <asp:Literal ID="litPhanTrang" runat="server" />

    <asp:Panel ID="pnlChiTiet" runat="server" Visible="false" CssClass="box">
        <h3><asp:Literal ID="litTieuDe" runat="server" /></h3>
        <p><asp:Label ID="lblCanhBao" runat="server" CssClass="tag c0" Visible="false" /></p>
        <p><b>Khách hàng:</b> <asp:Label ID="lblKhach" runat="server" /></p>
        <p><b>Email:</b> <asp:Label ID="lblEmail" runat="server" /></p>
        <p><b>Số điện thoại:</b> <asp:Label ID="lblSoDienThoai" runat="server" /></p>
        <p><b>Homestay:</b> <asp:Label ID="lblHomestay" runat="server" /></p>
        <p><b>Nhận / trả phòng:</b> <asp:Label ID="lblNgay" runat="server" /></p>
        <p><b>Tổng tiền:</b> <asp:Label ID="lblTongTien" runat="server" /></p>
        <p><b>Thanh toán:</b> <asp:Label ID="lblThanhToan" runat="server" /></p>
        <p><b>Trạng thái:</b> <asp:Label ID="lblTrangThai" runat="server" /></p>
        <p><b>Ghi chú:</b> <asp:Label ID="lblGhiChu" runat="server" /></p>
        <div class="row">
            <asp:Button ID="btnXacNhan" runat="server" Text="Đã nhận cọc 30% và xác nhận đơn" CssClass="pri" OnClick="btnXacNhan_Click" />
            <asp:Button ID="btnTuChoi" runat="server" Text="Từ chối" OnClick="btnTuChoi_Click" OnClientClick="return confirm('Từ chối đơn này?');" />
            <asp:Button ID="btnHuy" runat="server" Text="Hủy đơn" OnClick="btnHuy_Click" OnClientClick="return confirm('Hủy đơn này?');" />
            <asp:Button ID="btnGhiNhan" runat="server" Text="Khách check-in, thu phần còn lại" CssClass="pri" OnClick="btnGhiNhan_Click" OnClientClick="return confirm('Đã thu đủ tiền của khách?');" />
            <asp:Button ID="btnKhongDen" runat="server" Text="Khách không đến" OnClick="btnKhongDen_Click" OnClientClick="return confirm('Đóng đơn vì khách không đến? Khách mất tiền cọc.');" />
            <asp:Button ID="btnHoanThanh" runat="server" Text="Xác nhận hoàn thành" CssClass="pri" OnClick="btnHoanThanh_Click" OnClientClick="return confirm('Đánh dấu đơn hoàn thành?');" />
        </div>
        <p><a href="<%= ResolveUrl("~/Admin/DonDatPhong.aspx") %>">Đóng</a></p>
    </asp:Panel>
</asp:Content>
