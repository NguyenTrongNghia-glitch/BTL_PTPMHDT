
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
            Theo dõi các chuyến nghỉ dưỡng và đơn đặt phòng của bạn.
        </p>

        <asp:Repeater ID="rptLichSu" runat="server">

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
                        <%# Eval("ThanhToan.PhuongThuc") ?? "Chưa thanh toán" %>
                    </div>

                </div>

            </ItemTemplate>

        </asp:Repeater>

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
