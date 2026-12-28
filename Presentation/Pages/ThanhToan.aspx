
<%@ Page Title="Thanh toán"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ThanhToan.aspx.cs"
    Inherits="Presentation.Pages.ThanhToan" %>

<asp:Content ID="TitleContent"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Thanh toán
</asp:Content>

<asp:Content ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>
        .payment-page {
            max-width: 1050px;
            margin: 45px auto 70px;
            padding: 0 20px;
        }

        .payment-title {
            color: #173b57;
            font-size: 30px;
            font-weight: 700;
            margin-bottom: 8px;
        }

        .payment-subtitle {
            color: #718096;
            margin-bottom: 28px;
        }

        .payment-layout {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 24px;
            align-items: start;
        }

        .payment-card {
            background: #fff;
            padding: 26px;
            border-radius: 14px;
            box-shadow: 0 5px 22px rgba(0,0,0,.06);
            border: 1px solid #e8eef2;
        }

        .payment-card h3 {
            color: #173b57;
            font-size: 20px;
            margin: 0 0 22px;
        }

        .payment-row {
            display: flex;
            justify-content: space-between;
            gap: 15px;
            padding: 14px 0;
            border-bottom: 1px solid #edf1f4;
            color: #667788;
        }

        .payment-row strong {
            color: #263b4d;
            text-align: right;
        }

        .payment-total {
            margin-top: 22px;
            color: #e36c36;
            font-size: 23px;
            font-weight: 700;
        }

        .payment-note {
            background: #f1f8fc;
            border: 1px solid #d8eaf4;
            padding: 17px;
            border-radius: 10px;
            color: #36576b;
            line-height: 1.7;
            margin: 18px 0;
        }

        .payment-method {
            list-style: none;
            margin: 0;
            padding: 0;
        }

        .payment-method li {
            display: flex;
            align-items: center;
            width: 100%;
            min-height: 58px;
            box-sizing: border-box;
            margin-bottom: 12px;
            padding: 0 16px;
            border: 1px solid #d5dfe6;
            border-radius: 10px;
            color: #34495e;
        }

        .payment-method li:focus-within {
            border-color: #087eaf;
        }

        .payment-method input {
            flex: 0 0 auto;
            margin: 0 12px 0 0;
        }

        .payment-method label {
            flex: 1;
            margin: 0;
            padding: 16px 0;
            cursor: pointer;
        }

        .payment-field {
            margin-bottom: 18px;
        }

        .payment-field label {
            display: block;
            color: #34495e;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .payment-input {
            width: 100%;
            box-sizing: border-box;
            padding: 12px 14px;
            border: 1px solid #d5dfe6;
            border-radius: 8px;
            font-size: 15px;
            outline: none;
        }

        .payment-input:focus {
            border-color: #087eaf;
        }

        .payment-button {
            width: 100%;
            padding: 14px;
            border: none;
            border-radius: 9px;
            background: #087eaf;
            color: white;
            font-size: 16px;
            font-weight: 700;
            cursor: pointer;
            margin-top: 15px;
        }

        .payment-button:hover {
            background: #06678f;
        }

        .payment-button:disabled {
            background: #9aaab5;
            cursor: not-allowed;
        }

        .payment-message {
            display: block;
            padding: 13px;
            margin-bottom: 20px;
            border-radius: 8px;
            color: #245b3c;
            background: #effaf2;
            border: 1px solid #ccebd5;
            line-height: 1.6;
        }

        .payment-error {
            color: #b54747;
            background: #fff1f1;
            border-color: #f4cccc;
        }

        .qr-image {
            width: 190px;
            height: 190px;
            object-fit: contain;
            display: block;
            margin: 15px auto;
        }

        .payment-status {
            color: #087eaf;
            font-weight: 600;
        }

        .payment-hint {
            font-size: 13px;
            color: #718096;
        }

        @media(max-width: 750px) {
            .payment-layout {
                grid-template-columns: 1fr;
            }

            .payment-title {
                font-size: 25px;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="payment-page">

        <h2 class="payment-title">
            Thanh toán đặt phòng
        </h2>

        <p class="payment-subtitle">
            Kiểm tra thông tin đặt phòng và lựa chọn phương thức thanh toán.
        </p>

        <asp:Label
            ID="lblThongBao"
            runat="server"
            Visible="false"
            CssClass="payment-message" />

        <div class="payment-layout">

            <!-- THÔNG TIN ĐƠN HÀNG -->
            <div class="payment-card">

                <h3>Thông tin đặt phòng</h3>

                <div class="payment-row">
                    <span>Mã đơn hàng</span>
                    <strong>
                        #<asp:Label ID="lblMaDon" runat="server" />
                    </strong>
                </div>

                <div class="payment-row">
                    <span>Ngày đặt</span>
                    <strong>
                        <asp:Label ID="lblNgayDat" runat="server" />
                    </strong>
                </div>

                <div class="payment-row">
                    <span>Ngày nhận phòng</span>
                    <strong>
                        <asp:Label ID="lblNgayNhan" runat="server" />
                    </strong>
                </div>

                <div class="payment-row">
                    <span>Ngày trả phòng</span>
                    <strong>
                        <asp:Label ID="lblNgayTra" runat="server" />
                    </strong>
                </div>

                <div class="payment-row">
                    <span>Số lượng khách</span>
                    <strong>
                        <asp:Label ID="lblSoKhach" runat="server" />
                    </strong>
                </div>

                <div class="payment-row">
                    <span>Trạng thái đơn</span>
                    <strong class="payment-status">
                        <asp:Label ID="lblTrangThai" runat="server" />
                    </strong>
                </div>

                <div class="payment-total">
                    Tổng thanh toán:
                    <asp:Label ID="lblTongTien" runat="server" />
                </div>

            </div>

            <!-- PHƯƠNG THỨC THANH TOÁN -->
            <div class="payment-card">

                <h3>Phương thức thanh toán</h3>

                <asp:RadioButtonList
                    ID="rblPhuongThuc"
                    runat="server"
                    AutoPostBack="true"
                    CssClass="payment-method"
                    RepeatLayout="UnorderedList"
                    OnSelectedIndexChanged="RblPhuongThuc_SelectedIndexChanged">

                    <asp:ListItem
                        Text="Tiền mặt (cọc 50%, trả nốt khi nhận phòng)"
                        Value="COD"
                        Selected="True" />

                    <asp:ListItem
                        Text="Thanh toán bằng mã QR (mô phỏng)"
                        Value="QR" />

                </asp:RadioButtonList>

                <!-- COD -->
                <asp:Panel
                    ID="pnlCOD"
                    runat="server">

                    <div class="payment-note">

                        <h4>Thanh toán COD</h4>

                        <p>
                            Bạn thanh toán trực tiếp khi đến nhận phòng.
                        </p>

                        <p>
                            Sau khi Admin xác nhận đơn, đơn hàng sẽ
                            được chấp nhận.
                        </p>

                        <p>
                            Tiền cọc 50%:
                            <strong>
                                <asp:Label
                                    ID="lblTienCOD"
                                    runat="server" />
                            </strong>
                        </p>

                        <p class="payment-hint">
                            Trạng thái thanh toán ban đầu: Chờ thanh toán.
                        </p>

                    </div>

                </asp:Panel>

                <!-- QR -->
                <asp:Panel
                    ID="pnlQR"
                    runat="server"
                    Visible="false">

                    <div class="payment-note">

                        <h4>Thanh toán QR mô phỏng</h4>

                        <p>
                            Chức năng mô phỏng, không thực hiện
                            giao dịch ngân hàng thật.
                        </p>

                        <img
                            src="<%= ResolveUrl("~/Images/qr-booknest-demo.png") %>"
                            alt="QR thanh toán mô phỏng"
                            class="qr-image" />

                        <p>
                            Nội dung chuyển khoản:
                            <strong>
                                HOMESTAY
                                <asp:Label
                                    ID="lblMaDonQR"
                                    runat="server" />
                            </strong>
                        </p>
                        <div class="payment-field">
                            <label>Mã giao dịch tự động</label>

                            <asp:Label
                                ID="lblMaGiaoDich"
                                runat="server"
                                CssClass="payment-status"
                                Visible="false">
                            </asp:Label>

                            <p class="payment-hint">
                                Mã giao dịch được hệ thống tự động tạo.
                               
                            </p>
                        </div>
                        <p>
                            Tiền cọc 50%:
                            <strong>
                                <asp:Label
                                    ID="lblTienQR"
                                    runat="server" />
                            </strong>
                        </p>

                        <p class="payment-hint">
                            Thanh toán sẽ được Admin kiểm tra và xác nhận.
                        </p>

                    </div>

                    

                </asp:Panel>

                <asp:Button
                    ID="btnGuiYeuCau"
                    runat="server"
                    Text="Xác nhận phương thức thanh toán"
                    CssClass="payment-button"
                    OnClick="BtnGuiYeuCau_Click" />

            </div>

        </div>

    </div>

</asp:Content>
