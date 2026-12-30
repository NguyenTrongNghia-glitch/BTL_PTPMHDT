<%@ Page Title="Chi tiết Homestay"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ChiTiet.aspx.cs"
    Inherits="Presentation.Pages.ChiTiet" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Chi tiết Homestay
</asp:Content>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .detail-page {
            max-width: 1150px;
            margin: 35px auto 60px;
            padding: 0 20px;
        }

        .back-link {
            display: inline-block;
            color: #087eaf;
            text-decoration: none;
            margin-bottom: 22px;
        }

        .detail-title {
            color: #173b57;
            font-size: 30px;
            font-weight: 700;
            margin-bottom: 10px;
        }

        .detail-address {
            color: #718096;
            margin-bottom: 25px;
        }

        .detail-layout {
            display: grid;
            grid-template-columns: 1.7fr 1fr;
            gap: 30px;
        }

        .main-photo {
            width: 100%;
            height: 430px;
            object-fit: cover;
            border-radius: 16px;
            background: #edf2f7;
        }

        .detail-card {
            background: white;
            border: 1px solid #e6edf2;
            border-radius: 15px;
            padding: 24px;
            box-shadow: 0 5px 20px rgba(20,55,80,.05);
        }

        .detail-card h3 {
            color: #173b57;
            font-size: 20px;
            margin: 0 0 18px;
        }

        .detail-price {
            color: #e36c36;
            font-size: 26px;
            font-weight: 700;
            margin-bottom: 20px;
        }

        .detail-price small {
            color: #8493a0;
            font-size: 14px;
            font-weight: 400;
        }

        .detail-item {
            padding: 13px 0;
            border-bottom: 1px solid #edf1f4;
            color: #526779;
        }

        .detail-item strong {
            color: #263f52;
        }

        .description {
            margin-top: 28px;
            padding: 25px;
            background: white;
            border: 1px solid #e6edf2;
            border-radius: 15px;
        }

        .description h3 {
            color: #173b57;
            margin-top: 0;
        }

        .description-content {
            color: #657789;
            line-height: 1.8;
            white-space: pre-line;
        }

        .btn-booking {
            display: block;
            text-align: center;
            margin-top: 22px;
            padding: 14px;
            border-radius: 9px;
            background: #087eaf;
            color: white;
            font-weight: 600;
            text-decoration: none;
        }

        .btn-booking:hover {
            background: #06678f;
            color: white;
            text-decoration: none;
        }

        .message {
            display: block;
            padding: 35px;
            text-align: center;
            color: #718096;
            background: #f7fafc;
            border-radius: 14px;
        }

        .review-box {
            margin-top: 28px;
            padding: 25px;
            background: white;
            border: 1px solid #e6edf2;
            border-radius: 15px;
        }

        .review-box h3 {
            color: #173b57;
            margin-top: 0;
        }

        .stars-input {
            display: inline-flex;
            flex-direction: row-reverse;
        }

        .stars-input input {
            position: absolute;
            opacity: 0;
        }

        .stars-input label {
            font-size: 34px;
            color: #cfd8df;
            cursor: pointer;
            padding: 0 2px;
        }

        .stars-input input:checked + label,
        .stars-input input:checked + label ~ label,
        .stars-input label:hover,
        .stars-input label:hover ~ label,
        .stars-input input:focus-visible + label {
            color: #f5a623;
        }

        .review-input {
            display: block;
            width: 100%;
            box-sizing: border-box;
            margin: 10px 0;
            padding: 12px;
            border: 1px solid #d5dfe6;
            border-radius: 8px;
            font-family: inherit;
        }

        .review-button {
            padding: 11px 24px;
            border: none;
            border-radius: 8px;
            background: #087eaf;
            color: white;
            font-weight: 700;
            cursor: pointer;
        }

        .review-item {
            padding: 16px 0;
            border-top: 1px solid #edf1f4;
        }

        .review-stars {
            color: #f5a623;
            letter-spacing: 2px;
        }

        .review-date,
        .review-hint {
            color: #8493a0;
            font-size: 14px;
        }

        .review-message {
            display: block;
            margin: 10px 0;
            color: #087eaf;
            font-weight: 600;
        }

        @media (max-width: 800px) {
            .detail-layout {
                grid-template-columns: 1fr;
            }

            .main-photo {
                height: 300px;
            }
        }

        .amenities {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
            gap: 14px;
            list-style: none;
            padding: 0;
            color: #526779;
        }

        .amenities li::before {
            content: "✓";
            color: #087eaf;
            font-weight: 700;
            margin-right: 10px;
        }

        .amenities li.none::before {
            content: none;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="detail-page">

        <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>" class="back-link">
            ← Quay lại danh sách Homestay
        </a>

        <asp:Panel ID="pnlChiTiet" runat="server" Visible="false">

            <h1 class="detail-title">
                <asp:Label ID="lblTenHomestay" runat="server" />
            </h1>

            <div class="detail-address">
                📍 <asp:Label ID="lblDiaChi" runat="server" />
            </div>

            <div class="detail-layout">

                <div>
                    <asp:Image ID="imgHomestay"
                        runat="server"
                        CssClass="main-photo"
                        AlternateText="Ảnh Homestay" />
                </div>

                <div class="detail-card">

                    <h3>Thông tin Homestay</h3>

                    <div class="detail-price">
                        <asp:Label ID="lblGia" runat="server" />
                        <small>/ đêm</small>
                    </div>

                    <div class="detail-item">
                        Loại Homestay:
                        <strong><asp:Label ID="lblLoai" runat="server" /></strong>
                    </div>

                    <div class="detail-item">
                        Sức chứa:
                        <strong><asp:Label ID="lblSoKhach" runat="server" /></strong>
                        khách
                    </div>

                    <div class="detail-item">
                        Phòng ngủ:
                        <strong><asp:Label ID="lblPhongNgu" runat="server" /></strong>
                    </div>

                    <div class="detail-item">
                        Phòng tắm:
                        <strong><asp:Label ID="lblPhongTam" runat="server" /></strong>
                    </div>

                    <% if ((Session["VaiTro"] as string) != "Admin") { %>
                    <a href='<%= ResolveUrl("~/Pages/DatPhong.aspx?id=") %><%= Request.QueryString["id"] %>'
                       class="btn-booking">
                        Đặt phòng ngay
                    </a>
                    <% } %>

                </div>
            </div>

            <div class="description">
                <h3>Tiện nghi</h3>
                <ul class="amenities">
                    <%= TaoTienNghi() %>
                </ul>
            </div>

            <div class="description">
                <h3>Giới thiệu Homestay</h3>
                <div class="description-content">
                    <asp:Literal ID="litMoTa" runat="server" />
                </div>
            </div>


            <div class="review-box">
                <h3>Đánh giá của khách</h3>

                <p>
                    <asp:Label ID="lblTongDanhGia" runat="server" />
                </p>

                <asp:Label ID="lblThongBaoDanhGia"
                    runat="server"
                    CssClass="review-message" />

                <asp:Panel ID="pnlGuiDanhGia" runat="server" Visible="false">

                    <asp:RadioButtonList ID="rblSoSao"
                        runat="server"
                        CssClass="stars-input"
                        RepeatLayout="Flow"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="5">★</asp:ListItem>
                        <asp:ListItem Value="4">★</asp:ListItem>
                        <asp:ListItem Value="3">★</asp:ListItem>
                        <asp:ListItem Value="2">★</asp:ListItem>
                        <asp:ListItem Value="1">★</asp:ListItem>
                    </asp:RadioButtonList>

                    <asp:TextBox ID="txtBinhLuan"
                        runat="server"
                        CssClass="review-input"
                        TextMode="MultiLine"
                        Rows="3"
                        MaxLength="1000"
                        placeholder="Chia sẻ trải nghiệm của bạn" />

                    <asp:Button ID="btnGuiDanhGia"
                        runat="server"
                        Text="Gửi đánh giá"
                        CssClass="review-button"
                        OnClick="BtnGuiDanhGia_Click" />

                </asp:Panel>

                <asp:Panel ID="pnlChuaDuocDanhGia" runat="server" CssClass="review-hint">
                    Bạn có thể đánh giá sau khi đăng nhập và đã lưu trú tại đây.
                </asp:Panel>

                <asp:Repeater ID="rptDanhGia" runat="server">
                    <ItemTemplate>
                        <div class="review-item">
                            <strong><%#: Eval("NguoiDung.HoTen") %></strong>
                            <span class="review-date">
                                <%#: Eval("NgayDanhGia", "{0:dd/MM/yyyy}") %>
                            </span>
                            <div class="review-stars">
                                <%#: HienSao(Eval("SoSao")) %>
                            </div>
                            <div><%#: Eval("NoiDung") %></div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:Literal ID="litPhanTrang" runat="server" />
            </div>

        </asp:Panel>

        <asp:Label ID="lblThongBao"
            runat="server"
            CssClass="message"
            Visible="false" />

    </div>

</asp:Content>