<%@ Page Title="Hóa đơn thanh toán" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="HoaDon.aspx.cs" Inherits="Presentation.Admin.HoaDon" %>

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

        <asp:HiddenField ID="hfMa" runat="server" />

        <div class="grid grid-cols-2 lg:grid-cols-4 gap-4 mb-4 no-print">
            <div class="admin-card p-4"><div class="text-xs text-slate-500">Tổng hóa đơn</div><div class="text-2xl font-extrabold text-slate-800 mt-1"><asp:Literal ID="litTong" runat="server" /></div></div>
            <div class="admin-card p-4"><div class="text-xs text-slate-500">Đã thanh toán</div><div class="text-2xl font-extrabold text-emerald-600 mt-1"><asp:Literal ID="litDaTra" runat="server" /></div></div>
            <div class="admin-card p-4"><div class="text-xs text-slate-500">Chờ xác nhận</div><div class="text-2xl font-extrabold text-amber-600 mt-1"><asp:Literal ID="litCho" runat="server" /></div></div>
            <div class="admin-card p-4"><div class="text-xs text-slate-500">Đã hoàn tiền</div><div class="text-2xl font-extrabold text-rose-600 mt-1"><asp:Literal ID="litHoan" runat="server" /></div></div>
        </div>

        <asp:Panel runat="server" DefaultButton="btnLoc" CssClass="admin-card p-3.5 mb-4 flex flex-wrap items-center gap-2.5 no-print">
            <asp:TextBox ID="txtTim" runat="server" placeholder="Tìm mã HĐ hoặc tên khách..." CssClass="flex-1 min-w-[180px] px-3 py-2 rounded-xl border border-line text-xs" />
            <asp:TextBox ID="txtTu" runat="server" TextMode="Date" ToolTip="Từ ngày" CssClass="px-3 py-2 rounded-xl border border-line text-xs" />
            <asp:TextBox ID="txtDen" runat="server" TextMode="Date" ToolTip="Đến ngày" CssClass="px-3 py-2 rounded-xl border border-line text-xs" />
            <asp:DropDownList ID="ddlPhuongThuc" runat="server" CssClass="px-3 py-2 rounded-xl border border-line text-xs">
                <asp:ListItem Value="">QR và COD</asp:ListItem><asp:ListItem>QR</asp:ListItem><asp:ListItem>COD</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="px-3 py-2 rounded-xl border border-line text-xs">
                <asp:ListItem Value="">Mọi trạng thái</asp:ListItem><asp:ListItem>Chờ xác nhận</asp:ListItem><asp:ListItem>Đã đặt cọc</asp:ListItem>
                <asp:ListItem>Đã thanh toán</asp:ListItem><asp:ListItem>Đã hoàn tiền</asp:ListItem><asp:ListItem>Giữ cọc</asp:ListItem><asp:ListItem>Đã hủy</asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnLoc" runat="server" Text="Lọc" OnClick="BtnLoc_Click" CssClass="px-4 py-2 rounded-xl bg-brand text-white text-xs font-bold hover:bg-brand-dark" />
            <asp:Button ID="btnCsv" runat="server" Text="Xuất CSV" OnClick="BtnCsv_Click" CssClass="px-4 py-2 rounded-xl bg-brand text-white text-xs font-bold hover:bg-brand-dark" />
        </asp:Panel>

        <div class="grid grid-cols-1 xl:grid-cols-12 gap-5">
            <div class="xl:col-span-7 admin-card overflow-hidden no-print">
                <div class="overflow-x-auto">
                    <table class="bang-lon w-full  text-left text-xs">
                        <thead class="bg-slate-50 text-slate-500 font-bold border-b border-line">
                            <tr><th class="px-2 py-3">Mã HĐ</th><th class="px-2 py-3">Khách</th><th class="px-2 py-3">Homestay</th>
                                <th class="px-2 py-3 text-right">Số tiền</th><th class="px-2 py-3 text-center">PT</th><th class="px-2 py-3 text-center">Trạng thái</th></tr>
                        </thead>
                        <tbody class="divide-y divide-line">
                            <asp:Repeater ID="rptHoaDon" runat="server" OnItemCommand="ChonHoaDon">
                                <ItemTemplate>
                                    <tr class='<%# Eval("MaDon").ToString() == hfMa.Value ? "bg-brand-light/50" : "hover:bg-slate-50" %>'>
                                        <td class="px-2 py-3"><asp:LinkButton runat="server" CommandName="Chon" CommandArgument='<%# Eval("MaDon") %>' CssClass="font-extrabold text-brand whitespace-nowrap"><%#: Eval("MaHoaDon") %></asp:LinkButton><div class="text-slate-400">Đơn #<%#: Eval("MaDon") %></div></td>
                                        <td class="px-2 py-3 font-medium text-slate-800"><%#: Eval("TenKhach") %></td>
                                        <td class="px-2 py-3 text-slate-500"><%#: Eval("TenHomestay") %></td>
                                        <td class="px-2 py-3 text-right font-bold whitespace-nowrap"><%#: Tien(Eval("TongTien")) %></td>
                                        <td class="px-2 py-3 text-center"><span class="px-2 py-0.5 rounded bg-slate-100 font-bold"><%#: Eval("PhuongThuc") %></span></td>
                                        <td class="px-2 py-3 text-center"><span class='<%# "px-2 py-0.5 rounded-full font-bold whitespace-nowrap " + Mau(Eval("TrangThai")) %>'><%#: Eval("TrangThai") %></span></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlTrong" runat="server" Visible="false" CssClass="p-5 text-xs text-slate-500">Không có hóa đơn phù hợp.</asp:Panel>
                <asp:Literal ID="litPhanTrang" runat="server" EnableViewState="false" />
            </div>

            <asp:Panel ID="pnlChiTiet" runat="server" CssClass="xl:col-span-5 admin-card p-5 print-area space-y-4">
                <div class="flex justify-between items-start border-b border-line pb-3">
                    <div>
                        <div class="text-xs font-bold text-brand uppercase">Chi tiết hóa đơn</div>
                        <h3 class="text-lg font-extrabold text-slate-800"><asp:Literal ID="litMaHd" runat="server" /></h3>
                        <div class="text-xs text-slate-400"><asp:Literal ID="litPhu" runat="server" /></div>
                    </div>
                    <asp:Label ID="lblTrangThai" runat="server" />
                </div>
                <div class="bg-surface rounded-xl p-3.5 text-xs space-y-1">
                    <div class="font-bold text-slate-800"><asp:Literal ID="litKhach" runat="server" Mode="Encode" /></div>
                    <div class="text-slate-500"><asp:Literal ID="litPhong" runat="server" Mode="Encode" /></div>
                </div>
                <div class="space-y-2 text-xs">
                    <div class="flex justify-between"><span><asp:Literal ID="litDem" runat="server" /></span><span class="font-semibold"><asp:Literal ID="litGoc" runat="server" /></span></div>
                    <div class="flex justify-between text-emerald-700"><span><asp:Literal ID="litMaGiam" runat="server" Mode="Encode" /></span><span class="font-semibold"><asp:Literal ID="litGiam" runat="server" /></span></div>
                    <div class="flex justify-between pt-2 border-t border-line text-base font-extrabold text-brand"><span>Tổng tiền</span><span><asp:Literal ID="litTongTien" runat="server" /></span></div>
                    <div class="flex justify-between"><span>Đã thu</span><span class="font-semibold"><asp:Literal ID="litDaThu" runat="server" /></span></div>
                    <div class="flex justify-between"><span>Còn lại</span><span class="font-semibold"><asp:Literal ID="litConLai" runat="server" /></span></div>
                </div>
                <div class="flex flex-wrap gap-2 pt-2 no-print">
                    <asp:Button ID="btnNhanCoc" runat="server" Text="Xác nhận đã nhận cọc" OnClick="BtnNhanCoc_Click" OnClientClick="return confirm('Đã nhận được tiền cọc của khách?');"
                        CssClass="px-4 py-2 rounded-xl bg-emerald-600 text-white text-xs font-bold hover:bg-emerald-700" />
                    <asp:Button ID="btnThuNot" runat="server" Text="Thu phần còn lại" OnClick="BtnThuNot_Click" OnClientClick="return confirm('Đã thu đủ tiền của khách?');"
                        CssClass="px-4 py-2 rounded-xl bg-emerald-600 text-white text-xs font-bold hover:bg-emerald-700" />
                    <button type="button" onclick="window.print()" class="px-4 py-2 rounded-xl bg-brand text-white text-xs font-bold hover:bg-brand-dark">In hóa đơn</button>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
