<%@ Page Title="Mã giảm giá" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="MaGiamGia.aspx.cs" Inherits="Presentation.Admin.MaGiamGia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Admin/m4.css") %>?v=<%= System.IO.File.GetLastWriteTime(Server.MapPath("~/Admin/m4.css")).Ticks %>" rel="stylesheet" />

    <style>
        /* Bảng cỡ lớn: muốn to/nhỏ hơn thì sửa font-size và padding bên dưới */
        .m4 table.bang-lon, .m4 table.bang-lon th, .m4 table.bang-lon td,
        .m4 table.bang-lon td a, .m4 table.bang-lon td div, .m4 table.bang-lon td span { font-size: 16px !important; }
        .m4 table.bang-lon th, .m4 table.bang-lon td { padding: 20px 10px !important; }
        .m4 table.bang-lon td a.cong-tac { zoom: 1.25; }
        .pager-bar a { min-width: 46px; height: 46px; font-size: 17px; }
    </style>

    <div class="m4">
        <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="admin-card p-3.5 mb-4 text-xs font-semibold no-print">
            <asp:Literal ID="litThongBao" runat="server" Mode="Encode" />
        </asp:Panel>

        <asp:HiddenField ID="hfSua" runat="server" />

        <div class="mb-5">
            <div class="text-xs font-bold text-slate-500 uppercase tracking-wider mb-3">5 voucher mới nhất</div>
            <div class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
                <asp:Repeater ID="rptThe" runat="server" OnItemCommand="Lenh">
                    <ItemTemplate>
                        <div class="voucher-ticket p-4 flex items-center gap-4">
                            <div class="w-24 shrink-0 text-center pr-3 border-r-2 border-dashed border-line">
                                <div class="text-xl font-extrabold text-brand"><%#: MucNgan(Container.DataItem) %></div>
                                <div class="text-[10px] font-bold text-slate-400 uppercase">Giảm ngay</div>
                            </div>
                            <div class="flex-1 min-w-0">
                                <div class="flex items-center justify-between gap-2">
                                    <span class="font-extrabold text-slate-800 text-sm"><%#: Eval("Ma.MaCode") %></span>
                                    <button type="button" data-code="<%#: Eval("Ma.MaCode") %>" onclick="navigator.clipboard.writeText(this.dataset.code); this.textContent='Đã chép';"
                                        class="px-2 py-0.5 rounded-lg bg-brand-light text-brand text-[10px] font-bold">Sao chép</button>
                                </div>
                                <div class="text-[11px] text-slate-500 truncate mt-0.5">HSD: <%#: Eval("Ma.NgayKetThuc", "{0:dd/MM/yyyy}") %> · Còn <%#: Eval("ConLai") %> lượt</div>
                                <div class="flex items-center justify-between mt-2">
                                    <span class='<%# (bool)Eval("Ma.TrangThai") ? "text-[10.5px] font-semibold text-emerald-600" : "text-[10.5px] font-semibold text-slate-400" %>'>
                                        <%# (bool)Eval("Ma.TrangThai") ? "Đang bật" : "Đã tạm tắt" %></span>
                                    <asp:LinkButton runat="server" CommandName="BatTat" CommandArgument='<%# Eval("Ma.MaGiam") %>' ToolTip="Bật hoặc tắt mã"
                                        CssClass='<%# CongTac(Eval("Ma.TrangThai")) %>'><span></span></asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlTrong" runat="server" Visible="false" CssClass="admin-card p-5 text-xs text-slate-500">Chưa có mã giảm giá nào.</asp:Panel>
        </div>

        <div class="grid grid-cols-1 xl:grid-cols-3 gap-5">
            <div class="xl:col-span-2 admin-card overflow-hidden">
                <div class="p-4 border-b border-line"><h3 class="font-bold text-slate-800 text-[15px]">Bảng quản lý mã giảm giá (Admin)</h3></div>
                <div class="overflow-x-auto">
                    <table class="bang-lon w-full  text-left text-xs">
                        <thead class="bg-slate-50 text-slate-500 font-bold border-b border-line">
                            <tr><th class="px-2 py-3">Mã</th><th class="px-2 py-3">Mức giảm</th><th class="px-2 py-3">Tối đa</th><th class="px-2 py-3">Tối thiểu</th>
                                <th class="px-2 py-3">Hiệu lực</th><th class="px-2 py-3 text-center">Còn lại</th><th class="px-2 py-3 text-center">Bật/Tắt</th><th class="px-2 py-3"></th></tr>
                        </thead>
                        <tbody class="divide-y divide-line">
                            <asp:Repeater ID="rptBang" runat="server" OnItemCommand="Lenh">
                                <ItemTemplate>
                                    <tr class="hover:bg-slate-50/70">
                                        <td class="px-2 py-3 font-extrabold text-brand"><%#: Eval("Ma.MaCode") %></td>
                                        <td class="px-2 py-3 font-bold"><%#: MucDayDu(Container.DataItem) %></td>
                                        <td class="px-2 py-3"><%#: Eval("Ma.GiamToiDa") == null ? "-" : Tien(Eval("Ma.GiamToiDa")) %></td>
                                        <td class="px-2 py-3"><%#: Tien(Eval("Ma.DonToiThieu")) %></td>
                                        <td class="px-2 py-3 text-slate-500"><%#: Eval("Ma.NgayBatDau", "{0:dd/MM/yy}") %><br />→ <%#: Eval("Ma.NgayKetThuc", "{0:dd/MM/yy}") %></td>
                                        <td class="px-2 py-3 text-center font-bold"><%#: Eval("ConLai") %>/<%#: Eval("Ma.SoLuot") %></td>
                                        <td class="px-2 py-3 text-center">
                                            <asp:LinkButton runat="server" CommandName="BatTat" CommandArgument='<%# Eval("Ma.MaGiam") %>' CssClass='<%# CongTac(Eval("Ma.TrangThai")) %>'><span></span></asp:LinkButton>
                                        </td>
                                        <td class="px-2 py-3 whitespace-nowrap">
                                            <asp:LinkButton runat="server" CommandName="Sua" CommandArgument='<%# Eval("Ma.MaGiam") %>' CssClass="text-brand font-bold mr-2">Sửa</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="Xoa" CommandArgument='<%# Eval("Ma.MaGiam") %>' Visible='<%# !(bool)Eval("DaCoDon") %>'
                                                OnClientClick="return confirm('Xóa mã này?');" CssClass="text-rose-600 font-bold">Xóa</asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Literal ID="litPhanTrang" runat="server" EnableViewState="false" />
            </div>

            <div class="space-y-4">
                <asp:Panel runat="server" DefaultButton="btnLuu" CssClass="admin-card p-4 space-y-2.5 text-xs">
                    <div class="font-bold text-slate-800 text-sm"><asp:Literal ID="litTieuDeForm" runat="server" /></div>
                    <div class="grid grid-cols-2 gap-2">
                        <asp:TextBox ID="txtCode" runat="server" MaxLength="30" placeholder="Mã (VD: HE2027)" CssClass="px-3 py-2 rounded-xl border border-line text-xs uppercase" />
                        <asp:DropDownList ID="ddlLoai" runat="server" CssClass="px-3 py-2 rounded-xl border border-line text-xs">
                            <asp:ListItem Value="PhanTram">Phần trăm (%)</asp:ListItem>
                            <asp:ListItem Value="SoTien">Số tiền (đ)</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="grid grid-cols-3 gap-2">
                        <label>Mức giảm<asp:TextBox ID="txtMuc" runat="server" TextMode="Number" CssClass="px-3 py-2 rounded-xl border border-line text-xs w-full mt-1" /></label>
                        <label>Tối đa (đ)<asp:TextBox ID="txtToiDa" runat="server" TextMode="Number" CssClass="px-3 py-2 rounded-xl border border-line text-xs w-full mt-1" /></label>
                        <label>Tối thiểu (đ)<asp:TextBox ID="txtToiThieu" runat="server" TextMode="Number" CssClass="px-3 py-2 rounded-xl border border-line text-xs w-full mt-1" /></label>
                    </div>
                    <div class="grid grid-cols-2 gap-2">
                        <label>Từ ngày<asp:TextBox ID="txtTu" runat="server" TextMode="Date" CssClass="px-3 py-2 rounded-xl border border-line text-xs w-full mt-1" /></label>
                        <label>Đến ngày<asp:TextBox ID="txtDen" runat="server" TextMode="Date" CssClass="px-3 py-2 rounded-xl border border-line text-xs w-full mt-1" /></label>
                    </div>
                    <label class="block">Tổng số lượt<asp:TextBox ID="txtSoLuot" runat="server" TextMode="Number" CssClass="px-3 py-2 rounded-xl border border-line text-xs w-full mt-1" /></label>
                    <asp:Button ID="btnLuu" runat="server" OnClick="BtnLuu_Click" CssClass="w-full px-4 py-2 rounded-xl bg-brand text-white text-xs font-bold hover:bg-brand-dark" />
                    <asp:LinkButton ID="btnHuySua" runat="server" Visible="false" OnClick="BtnHuySua_Click" CssClass="block text-center text-slate-500">Hủy sửa</asp:LinkButton>
                </asp:Panel>

                <asp:Panel runat="server" DefaultButton="btnThu" CssClass="admin-card p-4 space-y-2.5 text-xs">
                    <div class="font-bold text-slate-800 text-sm">Thử áp mã giảm giá (Phía User)</div>
                    <asp:TextBox ID="txtThuTien" runat="server" TextMode="Number" placeholder="Tiền đơn hàng" CssClass="px-3 py-2 rounded-xl border border-line text-xs w-full" />
                    <div class="flex gap-2">
                        <asp:TextBox ID="txtThuMa" runat="server" MaxLength="30" placeholder="Nhập mã..." CssClass="px-3 py-2 rounded-xl border border-line text-xs flex-1 min-w-0 uppercase" />
                        <asp:Button ID="btnThu" runat="server" Text="Áp dụng" OnClick="BtnThu_Click" CssClass="px-4 py-2 rounded-xl bg-brand text-white text-xs font-bold hover:bg-brand-dark" />
                    </div>
                    <asp:Label ID="lblThu" runat="server" Visible="false" />
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
