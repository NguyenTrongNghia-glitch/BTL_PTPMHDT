<%@ Page Title="Thông tin cá nhân"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ThongTinCaNhan.aspx.cs"
    Inherits="Presentation.Pages.TaiKhoan.ThongTinCaNhan" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Thông tin cá nhân
</asp:Content>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .profile-page {
            background: #f5f8fb;
            padding: 55px 20px;
            min-height: 650px;
        }

        .profile-card {
            max-width: 650px;
            margin: auto;
            padding: 35px;
            background: white;
            border-radius: 16px;
            box-shadow: 0 5px 25px rgba(0,0,0,.06);
        }

        .profile-card h2 {
            text-align: center;
            color: #173b57;
            margin-bottom: 8px;
        }

        .profile-description {
            text-align: center;
            color: #8995a1;
            margin-bottom: 30px;
        }

        .profile-field {
            margin-bottom: 18px;
        }

        .profile-field label {
            display: block;
            font-weight: 600;
            margin-bottom: 7px;
            color: #34495e;
        }

        .profile-input {
            width: 100%;
            height: 45px;
            padding: 10px 13px;
            border: 1px solid #dce5ec;
            border-radius: 8px;
            box-sizing: border-box;
        }

        .profile-input:focus {
            outline: none;
            border-color: #087eaf;
        }

        .profile-button {
            width: 100%;
            height: 47px;
            background: #087eaf;
            color: white;
            border: none;
            border-radius: 8px;
            font-weight: bold;
            cursor: pointer;
        }

        .profile-button:hover {
            background: #06678f;
        }

        .profile-message {
            display: block;
            text-align: center;
            margin-bottom: 20px;
            font-weight: 600;
        }

        .profile-links {
            margin-top: 25px;
            text-align: center;
        }

        .profile-links a {
            color: #087eaf;
            text-decoration: none;
            font-weight: 600;
        }

        .profile-error {
            color: #dc3545;
            display: block;
            font-size: 13px;
            margin-top: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="profile-page">
        <div class="profile-card">

            <h2>Thông tin cá nhân</h2>

            <p class="profile-description">
                Quản lý thông tin tài khoản của bạn.
            </p>

            <asp:Label ID="lblThongBao"
                runat="server"
                CssClass="profile-message" />

            <div class="profile-field">
                <label>Họ và tên</label>

                <asp:TextBox ID="txtHoTen"
                    runat="server"
                    CssClass="profile-input"
                    MaxLength="100" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtHoTen"
                    ErrorMessage="Vui lòng nhập họ tên."
                    CssClass="profile-error"
                    ValidationGroup="CapNhat"
                    Display="Dynamic" />
            </div>

            <div class="profile-field">
                <label>Email</label>

                <asp:TextBox ID="txtEmail"
                    runat="server"
                    CssClass="profile-input"
                    MaxLength="100" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtEmail"
                    ErrorMessage="Vui lòng nhập email."
                    CssClass="profile-error"
                    ValidationGroup="CapNhat"
                    Display="Dynamic" />

                <asp:RegularExpressionValidator
                    runat="server"
                    ControlToValidate="txtEmail"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="Email không hợp lệ."
                    CssClass="profile-error"
                    ValidationGroup="CapNhat"
                    Display="Dynamic" />
            </div>

            <div class="profile-field">
                <label>Số điện thoại</label>

                <asp:TextBox ID="txtSoDienThoai"
                    runat="server"
                    CssClass="profile-input"
                    MaxLength="15" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtSoDienThoai"
                    ErrorMessage="Vui lòng nhập số điện thoại."
                    CssClass="profile-error"
                    ValidationGroup="CapNhat"
                    Display="Dynamic" />
            </div>

            <div class="profile-field">
                <label>Địa chỉ</label>

                <asp:TextBox ID="txtDiaChi"
                    runat="server"
                    CssClass="profile-input"
                    MaxLength="255" />
            </div>

            <asp:Button ID="btnCapNhat"
                runat="server"
                Text="CẬP NHẬT THÔNG TIN"
                CssClass="profile-button"
                ValidationGroup="CapNhat"
                OnClick="BtnCapNhat_Click" />

            <div class="profile-links">
                <a href="<%= ResolveUrl("~/Pages/TaiKhoan/DoiMatKhau.aspx") %>">
                    Đổi mật khẩu
                </a>
            </div>

        </div>
    </div>

</asp:Content>