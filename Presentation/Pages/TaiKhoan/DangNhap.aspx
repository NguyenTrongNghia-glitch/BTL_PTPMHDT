<%@ Page Title="Đăng nhập"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="DangNhap.aspx.cs"
    Inherits="Presentation.Pages.TaiKhoan.DangNhap" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Đăng nhập
</asp:Content>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .login-page {
            min-height: 600px;
            padding: 65px 20px;
            background: #f5f9fc;
        }

        .login-card {
            max-width: 450px;
            margin: auto;
            padding: 38px;
            background: white;
            border-radius: 18px;
            box-shadow: 0 8px 30px rgba(20,55,80,.08);
        }

        .login-card h1 {
            text-align: center;
            color: #173b57;
            font-size: 28px;
            margin-bottom: 8px;
        }

        .login-subtitle {
            text-align: center;
            color: #8493a0;
            margin-bottom: 30px;
        }

        .login-field {
            margin-bottom: 20px;
        }

        .login-field label {
            display: block;
            font-weight: 600;
            color: #34495e;
            margin-bottom: 8px;
        }

        .login-input {
            width: 100%;
            height: 47px;
            padding: 0 13px;
            border: 1px solid #dce5ec;
            border-radius: 9px;
            box-sizing: border-box;
        }

        .login-input:focus {
            outline: none;
            border-color: #087eaf;
        }

        .login-button {
            width: 100%;
            height: 48px;
            background: #087eaf;
            color: white;
            border: none;
            border-radius: 9px;
            font-weight: 700;
            font-size: 16px;
            cursor: pointer;
            margin-top: 10px;
        }

        .login-button:hover {
            background: #06678f;
        }

        .login-message {
            display: block;
            text-align: center;
            margin-bottom: 20px;
            color: #dc3545;
            font-weight: 600;
        }

        .login-success {
            color: #16834b;
        }

        .login-footer {
            text-align: center;
            margin-top: 25px;
            color: #718096;
        }

        .login-footer a {
            color: #087eaf;
            font-weight: 600;
            text-decoration: none;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="login-page">

        <div class="login-card">

            <h1>Chào mừng trở lại!</h1>

            <p class="login-subtitle">
                Đăng nhập để tiếp tục hành trình của bạn.
            </p>

            <asp:Label ID="lblThongBao"
                runat="server"
                CssClass="login-message" />

            <div class="login-field">
                <label>Email hoặc tên đăng nhập</label>

                <asp:TextBox ID="txtTaiKhoan"
                    runat="server"
                    CssClass="login-input"
                    placeholder="Nhập email hoặc tên đăng nhập" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtTaiKhoan"
                    ErrorMessage="Vui lòng nhập tài khoản."
                    ForeColor="Red"
                    ValidationGroup="DangNhap"
                    Display="Dynamic" />
            </div>

            <div class="login-field">
                <label>Mật khẩu</label>

                <asp:TextBox ID="txtMatKhau"
                    runat="server"
                    CssClass="login-input"
                    TextMode="Password"
                    placeholder="Nhập mật khẩu" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtMatKhau"
                    ErrorMessage="Vui lòng nhập mật khẩu."
                    ForeColor="Red"
                    ValidationGroup="DangNhap"
                    Display="Dynamic" />
            </div>

            <asp:Button ID="btnDangNhap"
                runat="server"
                Text="ĐĂNG NHẬP"
                CssClass="login-button"
                ValidationGroup="DangNhap"
                OnClick="BtnDangNhap_Click" />

            <div class="login-footer">
                Chưa có tài khoản?
                <a href="<%= ResolveUrl("~/Pages/TaiKhoan/DangKy.aspx") %>">
                    Đăng ký ngay
                </a>
            </div>

        </div>

    </div>

</asp:Content>