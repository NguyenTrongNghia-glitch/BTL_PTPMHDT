<%@ Page Title="Yêu cầu hủy" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="YeuCauHuy.aspx.cs" Inherits="Presentation.Admin.YeuCauHuy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Yêu cầu hủy</h1>

    <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="box">
        <asp:Literal ID="litThongBao" runat="server" />
    </asp:Panel>

    <div class="box tb">
        <table>
            <tr><th>Mã đơn</th><th>Khách hàng</th><th>Homestay</th><th>Lý do hủy</th><th>Ngày gửi</th><th>Thanh toán</th><th>Thao tác</th></tr>
            <asp:Repeater ID="rptYeuCau" runat="server" OnItemCommand="rptYeuCau_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td>#<%# Eval("MaDonDatPhong") %></td>
                        <td><%# MaHoa(Eval("TenKhach")) %></td>
                        <td><%# MaHoa(Eval("TenHomestay")) %></td>
                        <td><%# MaHoa(Eval("LyDoHuy")) %></td>
                        <td><%# DinhNgay(Eval("NgayYeuCau")) %></td>
                        <td><%# MoTaThanhToan(Eval("PhuongThuc"), Eval("TrangThaiThanhToan"), Eval("CanHoanTien")) %></td>
                        <td>
                            <asp:LinkButton ID="btnDuyet" runat="server" CssClass="nut nut-duyet"
                                CommandName="Duyet" CommandArgument='<%# Eval("MaYeuCauHuy") %>'
                                OnClientClick="return confirm('Duyệt yêu cầu hủy này?');">✓ Duyệt</asp:LinkButton>
                            <asp:LinkButton ID="btnTuChoi" runat="server" CssClass="nut nut-tuchoi"
                                CommandName="TuChoi" CommandArgument='<%# Eval("MaYeuCauHuy") %>'
                                OnClientClick="return confirm('Từ chối yêu cầu này?');">✕ Từ chối</asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>

    <asp:Panel ID="pnlKhongCo" runat="server" Visible="false">
        <p>Không có yêu cầu hủy nào đang chờ duyệt.</p>
    </asp:Panel>
</asp:Content>
