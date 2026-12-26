<%@ Page Title="Đăng ký tài khoản"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="DangKy.aspx.cs"
    Inherits="Presentation.Pages.TaiKhoan.DangKy" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Đăng ký tài khoản
</asp:Content>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .account-page {
            min-height: 650px;
            padding: 55px 20px;
            background: #f5f9fc;
        }

        .account-card {
            max-width: 520px;
            margin: auto;
            padding: 35px;
            background: white;
            border-radius: 18px;
            box-shadow: 0 8px 30px rgba(20,55,80,.08);
        }

        .account-card h1 {
            text-align: center;
            color: #173b57;
            font-size: 28px;
            margin-bottom: 8px;
        }

        .account-subtitle {
            text-align: center;
            color: #8493a0;
            margin-bottom: 28px;
        }

        .account-field {
            margin-bottom: 18px;
        }

        .account-field label {
            display: block;
            font-weight: 600;
            color: #34495e;
            margin-bottom: 8px;
        }

        .account-input {
            width: 100%;
            height: 46px;
            padding: 0 13px;
            border: 1px solid #dce5ec;
            border-radius: 9px;
            box-sizing: border-box;
        }

        .account-input:focus {
            outline: none;
            border-color: #087eaf;
            box-shadow: 0 0 0 3px rgba(8,126,175,.1);
        }

        .field-error {
            display: block;
            color: #dc3545;
            font-size: 13px;
            margin-top: 5px;
        }

        .account-button {
            width: 100%;
            height: 48px;
            border: none;
            border-radius: 9px;
            background: #087eaf;
            color: white;
            font-size: 16px;
            font-weight: 700;
            cursor: pointer;
            margin-top: 10px;
        }

        .account-button:hover {
            background: #06678f;
        }

        .account-message {
            display: block;
            margin-bottom: 18px;
            color: #dc3545;
            text-align: center;
            font-weight: 600;
        }

        .account-footer {
            text-align: center;
            margin-top: 22px;
            color: #718096;
        }

        .account-footer a {
            color: #087eaf;
            font-weight: 600;
            text-decoration: none;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="account-page">

        <div class="account-card">

            <h1>Tạo tài khoản</h1>

            <p class="account-subtitle">
                Đăng ký để bắt đầu hành trình khám phá Homestay.
            </p>

            <asp:Label ID="lblThongBao"
                runat="server"
                CssClass="account-message" />

            <div class="account-field">
                <label>Họ và tên</label>

                <asp:TextBox ID="txtHoTen"
                    runat="server"
                    CssClass="account-input"
                    MaxLength="100"
                    placeholder="Nhập họ và tên" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtHoTen"
                    ErrorMessage="Vui lòng nhập họ tên."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />
            </div>

            <div class="account-field">
                <label>Email</label>

                <asp:TextBox ID="txtEmail"
                    runat="server"
                    CssClass="account-input"
                    MaxLength="100"
                    TextMode="Email"
                    placeholder="example@gmail.com" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtEmail"
                    ErrorMessage="Vui lòng nhập email."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />

                <asp:RegularExpressionValidator
                    runat="server"
                    ControlToValidate="txtEmail"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="Email không đúng định dạng."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />
            </div>

            <div class="account-field">
                <label>Tên đăng nhập</label>

                <asp:TextBox ID="txtTenDangNhap"
                    runat="server"
                    CssClass="account-input"
                    MaxLength="50"
                    placeholder="Nhập tên đăng nhập" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtTenDangNhap"
                    ErrorMessage="Vui lòng nhập tên đăng nhập."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />
            </div>

            <div class="account-field">
                <label>Số điện thoại</label>

                <asp:TextBox ID="txtSoDienThoai"
                    runat="server"
                    CssClass="account-input"
                    MaxLength="15"
                    placeholder="Nhập số điện thoại" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtSoDienThoai"
                    ErrorMessage="Vui lòng nhập số điện thoại."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />
            </div>

            <div class="account-field">
                <label>Mật khẩu</label>

                <asp:TextBox ID="txtMatKhau"
                    runat="server"
                    CssClass="account-input"
                    TextMode="Password"
                    MaxLength="100"
                    placeholder="Ít nhất 8 ký tự" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtMatKhau"
                    ErrorMessage="Vui lòng nhập mật khẩu."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />

                <asp:RegularExpressionValidator
                    runat="server"
                    ControlToValidate="txtMatKhau"
                    ValidationExpression="^.{8,100}$"
                    ErrorMessage="Mật khẩu phải có ít nhất 8 ký tự."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />
            </div>

            <div class="account-field">
                <label>Xác nhận mật khẩu</label>

                <asp:TextBox ID="txtXacNhanMatKhau"
                    runat="server"
                    CssClass="account-input"
                    TextMode="Password"
                    MaxLength="100"
                    placeholder="Nhập lại mật khẩu" />

                <asp:RequiredFieldValidator
                    runat="server"
                    ControlToValidate="txtXacNhanMatKhau"
                    ErrorMessage="Vui lòng xác nhận mật khẩu."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />

                <asp:CompareValidator
                    runat="server"
                    ControlToValidate="txtXacNhanMatKhau"
                    ControlToCompare="txtMatKhau"
                    ErrorMessage="Mật khẩu xác nhận không khớp."
                    CssClass="field-error"
                    ValidationGroup="DangKy"
                    Display="Dynamic" />
            </div>

            <asp:Button ID="btnDangKy"
                runat="server"
                Text="ĐĂNG KÝ TÀI KHOẢN"
                CssClass="account-button"
                ValidationGroup="DangKy"
                OnClick="BtnDangKy_Click" />

            <div class="account-footer">
                Đã có tài khoản?
                <a href="<%= ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx") %>">
                    Đăng nhập ngay
                </a>
            </div>

        </div>

    </div>

</asp:Content>