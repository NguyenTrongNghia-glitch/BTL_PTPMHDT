<%@ Page Title="Lịch phòng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="LichPhong.aspx.cs" Inherits="Presentation.Admin.LichPhong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /* Muốn to/nhỏ hơn: sửa line-height của .lp-o và font-size của .lp-bang */
        .lp-khung { background: #fff; border: 1px solid #e2e8f0; border-radius: 14px; padding: 20px; margin-bottom: 16px; }
        .lp-loc { display: flex; flex-wrap: wrap; gap: 14px; align-items: flex-end; font-size: 16px; }
        .lp-loc label { display: flex; flex-direction: column; gap: 6px; font-size: 15px; font-weight: 600; color: #64748b; }
        .lp-loc input, .lp-loc select, .lp-loc .lp-nut { height: 46px; margin: 0; box-sizing: border-box; font-size: 16px; }
        .lp-nut { display: inline-flex; align-items: center; padding: 8px 18px; border: 1px solid #cbd5e1; border-radius: 10px; background: #fff; color: #334155; font-weight: 700; font-size: 15px; text-decoration: none; cursor: pointer; }
        .lp-nut.chinh { background: #1f6f9f; border-color: #1f6f9f; color: #fff; }
        .lp-dau { display: flex; flex-wrap: wrap; justify-content: space-between; gap: 12px; align-items: center; margin-bottom: 14px; font-size: 16px; color: #64748b; }
        .lp-dau i { display: inline-block; width: 16px; height: 16px; border-radius: 50%; margin: 0 6px 0 16px; vertical-align: -2px; }
        .lp-cuon { overflow-x: auto; }
        .lp-bang { width: 100%; min-width: 1180px; border-collapse: collapse; font-size: 16px; }
        .lp-bang th, .lp-bang td { border-bottom: 1px solid #e2e8f0; padding: 16px 4px; text-align: center; }
        .lp-bang th { font-size: 16px; }
        .lp-bang .lp-ten { text-align: left; width: 260px; position: sticky; left: 0; background: #fff; padding-right: 10px; }
        .lp-ten b { font-size: 17px; }
        .lp-ten small { display: block; margin-top: 4px; font-size: 14px; color: #94a3b8; }
        .lp-o { display: block; min-width: 52px; line-height: 52px; border-radius: 14px; border: 1px solid #e2e8f0; text-decoration: none; font-weight: 700; font-size: 17px; color: #94a3b8; background: #f8fafc; }
        a.lp-o:hover { border-color: #1f6f9f; color: #1f6f9f; }
        .lp-o.cho { background: #fef3c7; border-color: #fcd34d; color: #92400e; }
        .lp-o.xn { background: #d1fae5; border-color: #6ee7b7; color: #065f46; }
        .lp-o.xong { background: #dbeafe; border-color: #93c5fd; color: #1e40af; }
        .lp-o.khoa { background: #e2e8f0; border-color: #cbd5e1; color: #475569; }
        .lp-o.chon { outline: 3px solid #1f6f9f; outline-offset: 2px; }
        .lp-bao { font-size: 16px; font-weight: 600; }
        .lp-trang .pager-bar a { min-width: 46px; height: 46px; font-size: 17px; }
    </style>

    <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="lp-khung lp-bao">
        <asp:Literal ID="litThongBao" runat="server" Mode="Encode" />
    </asp:Panel>

    <asp:Panel runat="server" DefaultButton="btnTim" CssClass="lp-khung lp-loc">
        <label>Tên, mô tả, địa chỉ<asp:TextBox ID="txtTim" runat="server" MaxLength="100" /></label>
        <label>Loại<asp:DropDownList ID="ddlLoai" runat="server" /></label>
        <label>Khu vực<asp:DropDownList ID="ddlKhuVuc" runat="server" /></label>
        <label>Trống từ ngày<asp:TextBox ID="txtTrongTu" runat="server" TextMode="Date" /></label>
        <label>Đến ngày trả<asp:TextBox ID="txtTrongDen" runat="server" TextMode="Date" /></label>
        <label>Xem lịch từ<asp:TextBox ID="txtXemTu" runat="server" TextMode="Date" /></label>
        <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" CssClass="lp-nut chinh" OnClick="BtnTim_Click" />
        <a class="lp-nut" href="<%= ResolveUrl("~/Admin/LichPhong.aspx") %>">Xóa lọc</a>
    </asp:Panel>

    <asp:Panel ID="pnlChiTiet" runat="server" Visible="false" CssClass="lp-khung">
        <div class="lp-dau">
            <strong><asp:Literal ID="litChon" runat="server" Mode="Encode" /></strong>
            <asp:HyperLink ID="lnkDong" runat="server" CssClass="lp-nut">Đóng</asp:HyperLink>
        </div>
        <asp:Panel ID="pnlDon" runat="server" CssClass="lp-loc">
            <asp:Literal ID="litDon" runat="server" />
        </asp:Panel>
        <asp:Panel ID="pnlKhoa" runat="server" CssClass="lp-loc">
            <span><asp:Literal ID="litKhoa" runat="server" Mode="Encode" /></span>
            <asp:Button ID="btnMoKhoa" runat="server" Text="Mở khóa" CssClass="lp-nut chinh" OnClick="BtnMoKhoa_Click"
                OnClientClick="return confirm('Mở khóa toàn bộ khoảng ngày này?');" />
        </asp:Panel>
        <asp:Panel ID="pnlTrongPhong" runat="server" DefaultButton="btnKhoa" CssClass="lp-loc">
            <label>Khóa từ ngày<asp:TextBox ID="txtKhoaTu" runat="server" TextMode="Date" /></label>
            <label>Đến hết ngày<asp:TextBox ID="txtKhoaDen" runat="server" TextMode="Date" /></label>
            <label>Lý do<asp:TextBox ID="txtLyDo" runat="server" MaxLength="255" /></label>
            <asp:Button ID="btnKhoa" runat="server" Text="Khóa phòng" CssClass="lp-nut chinh" OnClick="BtnKhoa_Click" />
        </asp:Panel>
    </asp:Panel>

    <div class="lp-khung">
        <div class="lp-dau">
            <div><asp:Literal ID="litDem" runat="server" />
                <i style="background:#fcd34d"></i>Chờ xác nhận<i style="background:#6ee7b7"></i>Đã xác nhận<i style="background:#93c5fd"></i>Đã hoàn thành<i style="background:#cbd5e1"></i>Khóa phòng</div>
            <div>
                <asp:HyperLink ID="lnkTruoc" runat="server" CssClass="lp-nut">‹ 14 ngày trước</asp:HyperLink>
                <asp:HyperLink ID="lnkHomNay" runat="server" CssClass="lp-nut">Hôm nay</asp:HyperLink>
                <asp:HyperLink ID="lnkSau" runat="server" CssClass="lp-nut">14 ngày sau ›</asp:HyperLink>
            </div>
        </div>
        <div class="lp-cuon"><asp:Literal ID="litLuoi" runat="server" /></div>
    </div>

    <div class="lp-trang">
        <asp:Literal ID="litPhanTrang" runat="server" />
    </div>
</asp:Content>
