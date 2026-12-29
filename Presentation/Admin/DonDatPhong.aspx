<%@ Page Title="Đơn đặt phòng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DonDatPhong.aspx.cs" Inherits="Presentation.Admin.DonDatPhong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Đơn đặt phòng</h1>

    <div class="kpi-hang">
        <%= TaoKpi() %>
    </div>

    <div class="tab-hang">
        <%= TaoTab() %>
    </div>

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
                        <td class="thao-tac">
                            <%# NutThaoTac(Eval("MaDonDatPhong"), Eval("TrangThai"), Eval("PhuongThuc"), Eval("CoYeuCauHuyChoDuyet")) %>
                            <a class="nut nut-xem" href="<%# LienKet(Eval("MaDonDatPhong")) %>">
                                <svg viewBox="0 0 24 24"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></svg>
                                Xem
                            </a>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>

    <asp:Panel ID="pnlKhongCo" runat="server" Visible="false">
        <p>Không có đơn đặt phòng phù hợp.</p>
    </asp:Panel>

    <asp:Literal ID="litPhanTrang" runat="server" />

    <asp:Panel ID="pnlChiTiet" runat="server" Visible="false">
        <a class="dd-nen" href="<%: LienKet(null) %>" aria-label="Đóng chi tiết"></a>
        <div class="dd-khung" role="dialog" aria-label="Chi tiết đơn đặt phòng">
            <div class="dd-dau">
                <div>
                    <small>Đơn đặt phòng</small>
                    <h3><asp:Literal ID="litTieuDe" runat="server" /></h3>
                </div>
                <a class="dd-dong" href="<%: LienKet(null) %>" title="Đóng">✕</a>
            </div>
            <asp:Label ID="lblTrangThai" runat="server" />

            <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="dd-bao">
                <asp:Literal ID="litThongBao" runat="server" />
            </asp:Panel>
            <asp:Label ID="lblCanhBao" runat="server" CssClass="dd-canhbao" Visible="false" />

            <div class="dd-o">
                <small>Chỗ nghỉ</small>
                <b><asp:Label ID="lblHomestay" runat="server" /></b>
                <asp:Label ID="lblSoDem" runat="server" />
                <asp:Label ID="lblNgay" runat="server" />
            </div>
            <div class="dd-o">
                <small>Thanh toán</small>
                <b class="dd-tien"><asp:Label ID="lblTongTien" runat="server" /></b>
                <asp:Label ID="lblThanhToan" runat="server" />
            </div>
            <div class="dd-o">
                <small>Liên hệ</small>
                <b><asp:Label ID="lblKhach" runat="server" /></b>
                <asp:Label ID="lblSoDienThoai" runat="server" />
                <asp:Label ID="lblEmail" runat="server" />
            </div>
            <div class="dd-o">
                <small>Ghi chú</small>
                <asp:Label ID="lblGhiChu" runat="server" />
            </div>

            <div class="dd-cuoi">
                <small>Ngày đặt: <asp:Literal ID="litNgayDat" runat="server" /></small>
                <asp:Label ID="lblHuongDan" runat="server" CssClass="dd-huongdan" />
                <div class="dd-nut">
                    <asp:Button ID="btnTuChoi" runat="server" Text="Từ chối" CssClass="dd-do" OnClick="btnTuChoi_Click" OnClientClick="return confirm('Từ chối đơn này?');" />
                    <asp:Button ID="btnHuy" runat="server" Text="Hủy đơn" CssClass="dd-do" OnClick="btnHuy_Click" OnClientClick="return confirm('Hủy đơn này?');" />
                    <asp:Button ID="btnKhongDen" runat="server" Text="Khách không đến" CssClass="dd-do" OnClick="btnKhongDen_Click" OnClientClick="return confirm('Đóng đơn vì khách không đến? Khách mất tiền cọc.');" />
                    <asp:Button ID="btnXacNhan" runat="server" Text="Đã nhận cọc 30% và xác nhận đơn" CssClass="pri" OnClick="btnXacNhan_Click" OnClientClick="return confirm('Đã nhận đủ tiền cọc của khách?');" />
                    <asp:Button ID="btnGhiNhan" runat="server" Text="Khách check-in, thu phần còn lại" CssClass="pri" OnClick="btnGhiNhan_Click" OnClientClick="return confirm('Đã thu đủ tiền của khách?');" />
                    <asp:Button ID="btnHoanThanh" runat="server" Text="Xác nhận hoàn thành" CssClass="pri" OnClick="btnHoanThanh_Click" OnClientClick="return confirm('Đánh dấu đơn hoàn thành?');" />
                </div>
            </div>
        </div>
        <script>
            document.addEventListener('keydown', function (e) {
                if (e.key === 'Escape') location.href = document.querySelector('.dd-dong').href;
            });
        </script>
    </asp:Panel>
</asp:Content>
