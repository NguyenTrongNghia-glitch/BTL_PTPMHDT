<%@ Page Title="Đặt phòng"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="DatPhong.aspx.cs"
    Inherits="Presentation.Pages.DatPhong" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Đặt phòng
</asp:Content>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .booking-page {
            max-width: 1100px;
            margin: 40px auto 70px;
            padding: 0 20px;
        }

        .booking-title {
            color: #173b57;
            font-size: 30px;
            font-weight: 700;
            margin-bottom: 8px;
        }

        .booking-subtitle {
            color: #718096;
            margin-bottom: 30px;
        }

        .booking-layout {
            display: grid;
            grid-template-columns: 1.4fr 1fr;
            gap: 25px;
        }

        .booking-card {
            background: #fff;
            padding: 26px;
            border: 1px solid #e6edf2;
            border-radius: 16px;
            box-shadow: 0 5px 20px rgba(20,55,80,.05);
        }

        .booking-card h3 {
            color: #173b57;
            margin: 0 0 22px;
            font-size: 20px;
        }

        .booking-field {
            margin-bottom: 19px;
        }

        .booking-field label {
            display: block;
            color: #34495e;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .booking-input {
            width: 100%;
            height: 45px;
            padding: 0 12px;
            border: 1px solid #dce5ec;
            border-radius: 9px;
            box-sizing: border-box;
        }

        .booking-input:focus {
            outline: none;
            border-color: #087eaf;
        }

        .booking-summary {
            background: #f6fafc;
            border-radius: 12px;
            padding: 20px;
        }

        .summary-row {
            display: flex;
            justify-content: space-between;
            padding: 13px 0;
            border-bottom: 1px solid #e4edf2;
            color: #637789;
        }

        .summary-total {
            color: #e36c36;
            font-size: 23px;
            font-weight: 700;
            margin-top: 18px;
        }

        .btn-confirm {
            width: 100%;
            height: 48px;
            margin-top: 22px;
            background: #087eaf;
            border: none;
            border-radius: 9px;
            color: white;
            font-size: 16px;
            font-weight: 700;
            cursor: pointer;
        }

        .btn-confirm:hover {
            background: #06678f;
        }

        .booking-message {
            display: block;
            margin-bottom: 18px;
            color: #d94848;
            font-weight: 600;
        }

        .booking-image {
            width: 100%;
            height: 190px;
            object-fit: cover;
            border-radius: 12px;
            margin-bottom: 15px;
        }

        .booking-card + .booking-card .summary-total { margin-bottom: 0; }
        .m4-code { display: flex; gap: 8px; margin-top: 16px; }
        .m4-code input { flex: 1; min-width: 0; text-transform: uppercase; }
        .m4-code input[type=submit] { padding: 0 18px; border: 0; border-radius: 9px; background: #1b6ea8; color: #fff; font-weight: 700; cursor: pointer; }
        .m4-result { display: block; margin-top: 10px; padding: 12px; border-radius: 12px; font-size: 14px; }
        .m4-result.ok { background: #ecfdf5; border: 1px solid #a7f3d0; color: #065f46; }
        .m4-result.error { background: #fff1f2; border: 1px solid #fecdd3; color: #be123c; }
        .m4-note { display: block; margin-top: 6px; color: #64748b; font-size: 12px; }
        .m4-lich { margin-top: 25px; }
        .m4-head { display: flex; flex-wrap: wrap; justify-content: space-between; align-items: center; gap: 10px; margin-bottom: 14px; }
        .m4-head h3 { margin: 0; }
        .m4-head button { width: 36px; height: 36px; border: 1px solid #e2e8f0; border-radius: 10px; background: #fff; cursor: pointer; }
        .m4-grid { display: grid; grid-template-columns: repeat(7, minmax(0, 1fr)); gap: 6px; text-align: center; }
        .m4-grid b { color: #94a3b8; font-size: 11px; }
        .m4-grid button { height: 40px; border: 1px solid #e2e8f0; border-radius: 12px; background: #fff; color: #334155; font-weight: 600; cursor: pointer; }
        .m4-grid button:hover { border-color: #1b6ea8; color: #1b6ea8; }
        .m4-grid button.sel { background: #1b6ea8; border-color: #1b6ea8; color: #fff; }
        .m4-grid button:disabled { background: #f1f5f9; border-color: #f1f5f9; color: #cbd5e1; text-decoration: line-through; cursor: not-allowed; }

        @media(max-width: 750px) {
            .booking-layout {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="booking-page">

        <h1 class="booking-title">Đặt phòng Homestay</h1>

        <p class="booking-subtitle">
            Hoàn tất thông tin để bắt đầu chuyến nghỉ dưỡng của bạn.
        </p>

        <asp:Label ID="lblThongBao"
            runat="server"
            CssClass="booking-message" />

        <div class="booking-layout">

            <!-- THÔNG TIN ĐẶT PHÒNG -->
            <div class="booking-card">

                <h3>Thông tin chuyến đi</h3>

                <div class="booking-field">
                    <label>Ngày nhận phòng</label>

                    <asp:TextBox ID="txtNgayNhan"
                        runat="server"
                        TextMode="Date"
                        CssClass="booking-input"
                        AutoPostBack="true"
                        OnTextChanged="TinhTien" />
                </div>

                <div class="booking-field">
                    <label>Ngày trả phòng</label>

                    <asp:TextBox ID="txtNgayTra"
                        runat="server"
                        TextMode="Date"
                        CssClass="booking-input"
                        AutoPostBack="true"
                        OnTextChanged="TinhTien" />
                </div>

                <div class="booking-field">
                    <label>Số lượng khách</label>

                    <asp:TextBox ID="txtSoKhach"
                        runat="server"
                        TextMode="Number"
                        Text="1"
                        CssClass="booking-input"
                        AutoPostBack="true"
                        OnTextChanged="TinhTien" />
                </div>

                <div class="booking-field">
                    <label>Ghi chú</label>

                    <asp:TextBox ID="txtGhiChu"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="3"
                        CssClass="booking-input"
                        placeholder="Yêu cầu đặc biệt (nếu có)" />
                </div>

            </div>

            <!-- TÓM TẮT -->
            <div class="booking-card">

                <h3>Thông tin Homestay</h3>

                <asp:Image ID="imgHomestay"
                    runat="server"
                    CssClass="booking-image" />

                <h3>
                    <asp:Label ID="lblTenHomestay" runat="server" />
                </h3>

                <div class="booking-summary">

                    <div class="summary-row">
                        <span>Giá mỗi đêm</span>
                        <strong>
                            <asp:Label ID="lblGiaMoiDem" runat="server" />
                        </strong>
                    </div>

                    <div class="summary-row">
                        <span>Số đêm</span>
                        <strong>
                            <asp:Label ID="lblSoDem" runat="server" Text="0" />
                        </strong>
                    </div>

                    <div class="summary-total">
                        Tổng tiền:
                        <asp:Label ID="lblTongTien" runat="server" Text="0 đ" />
                    </div>

                </div>

                <asp:Panel runat="server" DefaultButton="btnApMa" CssClass="m4-code">
                    <asp:TextBox ID="txtMaGiam" runat="server" MaxLength="30" CssClass="booking-input" placeholder="Nhập mã giảm giá" />
                    <asp:Button ID="btnApMa" runat="server" Text="Áp dụng" OnClick="TinhTien" />
                </asp:Panel>
                <asp:Label ID="lblMaGiam" runat="server" Visible="false" />

                <asp:Button ID="btnXacNhan"
                    runat="server"
                    Text="Xác nhận đặt phòng"
                    CssClass="btn-confirm"
                    OnClick="BtnXacNhan_Click" />

            </div>

        </div>

        <div id="m4Lich" class="booking-card m4-lich"
            data-in="<%= txtNgayNhan.ClientID %>"
            data-out="<%= txtNgayTra.ClientID %>">
            <div class="m4-head">
                <button type="button" id="m4Prev" aria-label="Tháng trước">&lsaquo;</button>
                <h3 id="m4Month"></h3>
                <button type="button" id="m4Next" aria-label="Tháng sau">&rsaquo;</button>
            </div>
            <div id="m4Grid" class="m4-grid"></div>
            <small class="m4-note">Lịch minh họa bằng dữ liệu mẫu. Phòng còn trống hay không được kiểm tra khi bạn bấm xác nhận.</small>
        </div>

    </div>

    <script src="<%= ResolveUrl("~/Scripts/m4-datphong.js") %>"></script>

</asp:Content>