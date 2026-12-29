<%@ Page Title="Lịch sử đặt phòng"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="LichSuDatPhong.aspx.cs"
    Inherits="Presentation.Pages.LichSuDatPhong" %>

<asp:Content ID="TitleContent"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Lịch sử đặt phòng
</asp:Content>

<asp:Content ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>
        .history-page {
            max-width: 1150px;
            margin: 45px auto;
            padding: 0 20px;
            min-height: 600px;
        }

        .history-title {
            color: #173b57;
            font-size: 30px;
            font-weight: 700;
        }

        .history-description {
            color: #7b8794;
            margin-bottom: 30px;
        }

        .history-card {
            background: white;
            border: 1px solid #e6edf2;
            border-radius: 14px;
            padding: 22px;
            margin-bottom: 20px;
            box-shadow: 0 4px 16px rgba(0,0,0,.04);
        }

        .history-name {
            color: #173b57;
            font-size: 21px;
            font-weight: 700;
        }

        .history-info {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 15px;
            margin: 20px 0;
        }

        .history-info div {
            background: #f6f9fb;
            padding: 13px;
            border-radius: 9px;
        }

        .history-info span {
            display: block;
            color: #82909d;
            font-size: 13px;
            margin-bottom: 5px;
        }

        .history-info strong {
            color: #34495e;
        }

        .history-total {
            color: #e36c36;
            font-size: 21px;
            font-weight: 700;
        }

        .history-status {
            display: inline-block;
            padding: 7px 13px;
            border-radius: 20px;
            background: #fff4df;
            color: #b7791f;
            font-size: 13px;
            font-weight: 700;
        }

        .history-cancel {
            margin-top: 16px;
            padding-top: 16px;
            border-top: 1px solid #edf1f4;
        }

        .history-reason {
            width: 100%;
            box-sizing: border-box;
            padding: 11px 13px;
            border: 1px solid #d5dfe6;
            border-radius: 8px;
            font-family: inherit;
        }

        .history-cancel-button {
            margin-top: 10px;
            padding: 10px 20px;
            border: 1px solid #d9534f;
            border-radius: 8px;
            background: #fff;
            color: #d9534f;
            font-weight: 700;
            cursor: pointer;
        }

        .history-cancel-button:hover {
            background: #d9534f;
            color: #fff;
        }

        .history-checkin-button {
            margin-top: 16px;
            padding: 11px 26px;
            border: 0;
            border-radius: 8px;
            background: #087eaf;
            color: #fff;
            font-weight: 700;
            cursor: pointer;
        }

        .history-checkin-button:hover {
            background: #066a94;
        }

        .history-checkin-button:disabled,
        .history-checkin-button[disabled] {
            background: #b8c4cc;
            cursor: not-allowed;
        }

        .history-checked-in {
            margin-top: 14px;
            color: #1e8e5a;
            font-weight: 700;
        }

        .history-pending {
            margin-top: 14px;
            color: #b7791f;
            font-weight: 600;
        }

        .history-message {
            display: block;
            padding: 13px;
            margin-bottom: 20px;
            border-radius: 8px;
            background: #f1f8fc;
            border: 1px solid #d8eaf4;
            color: #36576b;
        }

        .history-empty {
            background: white;
            padding: 50px 20px;
            text-align: center;
            border-radius: 14px;
            color: #82909d;
        }

        .history-empty a {
            display: inline-block;
            margin-top: 15px;
            background: #087eaf;
            color: white;
            padding: 11px 22px;
            border-radius: 8px;
            text-decoration: none;
        }

        @media(max-width:700px) {
            .history-info {
                grid-template-columns: 1fr 1fr;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="history-page">

        <h1 class="history-title">
            Lịch sử đặt phòng
        </h1>

        <p class="history-description">
            Theo dõi đơn đặt phòng của bạn. Chỉ được hủy khi Admin chưa xác nhận và trước giờ nhận phòng (14:00) ít nhất 12 tiếng.
        </p>

        <asp:Label ID="lblThongBao"
            runat="server"
            CssClass="history-message"
            Visible="false" />

        <asp:Repeater ID="rptLichSu"
            runat="server"
            OnItemCommand="RptLichSu_ItemCommand">

            <ItemTemplate>

                <div class="history-card">

                    <div class="history-name">
                        <%#: Eval("Homestay.TenHomestay") %>
                    </div>

                    <div class="history-info">

                        <div>
                            <span>Mã đơn đặt</span>
                            <strong>
                                #<%#: Eval("MaDonDatPhong") %>
                            </strong>
                        </div>

                        <div>
                            <span>Ngày đặt</span>
                            <strong>
                                <%#: Eval("NgayDat", "{0:dd/MM/yyyy HH:mm}") %>
                            </strong>
                        </div>

                        <div>
                            <span>Số khách</span>
                            <strong>
                                <%#: Eval("SoLuongKhach") %> khách
                            </strong>
                        </div>

                        <div>
                            <span>Ngày nhận phòng</span>
                            <strong>
                                <%#: Eval("NgayNhanPhong", "{0:dd/MM/yyyy}") %>
                            </strong>
                        </div>

                        <div>
                            <span>Ngày trả phòng</span>
                            <strong>
                                <%#: Eval("NgayTraPhong", "{0:dd/MM/yyyy}") %>
                            </strong>
                        </div>

                        <div>
                            <span>Trạng thái</span>
                            <strong class="history-status">
                                <%#: Eval("TrangThai") %>
                            </strong>
                        </div>

                    </div>

                    <div class="history-total">
                        Tổng tiền:
                        <%#: Eval("TongTien", "{0:N0}") %> đ
                    </div>

                    <div style="margin-top:15px;color:#82909d;">
                        Phương thức thanh toán:
                        <%#: Eval("ThanhToan.PhuongThuc") ?? "Chưa thanh toán" %>
                    </div>

                    <asp:PlaceHolder runat="server"
                        Visible='<%# CanDatCoc(Container.DataItem) %>'>
                        <p><a href='<%# ResolveUrl("~/Pages/ThanhToan.aspx?id=" + Eval("MaDonDatPhong")) %>'>
                            Đặt cọc 30% bằng QR</a></p>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder runat="server"
                        Visible='<%# HienNutCheckIn(Container.DataItem) %>'>
                        <div>
                            <asp:Button runat="server"
                                CommandName="CheckIn"
                                CommandArgument='<%# Eval("MaDonDatPhong") %>'
                                Text="Check-in"
                                CssClass="history-checkin-button"
                                Enabled='<%# CoTheCheckIn(Container.DataItem) %>'
                                OnClientClick="return confirm('Xác nhận check-in phòng?');" />
                        </div>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder runat="server"
                        Visible='<%# DaCheckIn(Container.DataItem) %>'>
                        <div class="history-checked-in">
                            ✓ Đã check-in
                        </div>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder runat="server"
                        Visible='<%# DangChoDuyet(Container.DataItem) %>'>
                        <div class="history-pending">
                            Yêu cầu hủy đang chờ Admin duyệt.
                        </div>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder runat="server"
                        Visible='<%# CoTheHuy(Container.DataItem) %>'>
                        <div class="history-cancel">
                            <asp:TextBox ID="txtLyDo"
                                runat="server"
                                CssClass="history-reason"
                                TextMode="MultiLine"
                                Rows="2"
                                MaxLength="1000"
                                placeholder="Nhập lý do hủy" />

                            <asp:Button runat="server"
                                CommandName="Huy"
                                CommandArgument='<%# Eval("MaDonDatPhong") %>'
                                Text='<%# ChuNutHuy(Container.DataItem) %>'
                                CssClass="history-cancel-button"
                                OnClientClick="return confirm('Bạn chắc chắn muốn hủy đơn này?');" />
                        </div>
                    </asp:PlaceHolder>

                </div>

            </ItemTemplate>

        </asp:Repeater>

        <asp:Literal ID="litPhanTrang" runat="server" />

        <asp:Panel ID="pnlKhongCoDon"
            runat="server"
            CssClass="history-empty"
            Visible="false">

            <h3>Bạn chưa có đơn đặt phòng nào.</h3>

            <p>Hãy khám phá những Homestay tuyệt vời của chúng tôi.</p>

            <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>">
                Khám phá Homestay
            </a>

        </asp:Panel>

    </div>

</asp:Content>