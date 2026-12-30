
<%@ Page Title="Trang chủ"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="Presentation.Default" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Trang chủ - Homestay Booking
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Css/home.css?v=4") %>"
          rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content3"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <!-- HERO -->
    <section class="hero">
        <div class="hero-content">
            <h1>Chọn một chỗ ở, rồi cứ thế lên đường</h1>
            <p>Homestay, villa và căn hộ nghỉ dưỡng cho chuyến đi sắp tới của bạn.</p>
        </div>
    </section>

    <!-- SEARCH -->
    <section class="search-wrapper">
        <div class="search-box">

            <div class="search-item">
                <div>
                    <label>Điểm đến</label>
                    <asp:TextBox ID="txtDiaDiem"
                        runat="server"
                        placeholder="Bạn muốn đi đâu?" />
                </div>
            </div>

            <div class="search-item">
                <div>
                    <label>Nhận phòng</label>
                    <asp:TextBox ID="txtNgayNhan"
                        runat="server"
                        TextMode="Date" />
                </div>
            </div>

            <div class="search-item">
                <div>
                    <label>Trả phòng</label>
                    <asp:TextBox ID="txtNgayTra"
                        runat="server"
                        TextMode="Date" />
                </div>
            </div>

            <div class="search-item">
                <div>
                    <label>Số khách</label>
                    <asp:DropDownList ID="ddlSoKhach"
                        runat="server">
                        <asp:ListItem Value="1">1 khách</asp:ListItem>
                        <asp:ListItem Value="2" Selected="True">2 khách</asp:ListItem>
                        <asp:ListItem Value="3">3 khách</asp:ListItem>
                        <asp:ListItem Value="4">4 khách</asp:ListItem>
                        <asp:ListItem Value="5">5 khách</asp:ListItem>
                        <asp:ListItem Value="6">6 khách</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <asp:Button ID="btnTimKiem"
                runat="server"
                Text="Tìm kiếm"
                CssClass="search-button"
                OnClick="BtnTimKiem_Click" />

        </div>
    </section>

    <!-- FEATURED HOMESTAYS -->
    <section class="home-section featured-section">

        <div class="section-heading heading-row">
            <div>
                                <h2>Chỗ ở đang mở đặt phòng</h2>
                            </div>

            <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>"
               class="view-all">
                Xem tất cả
            </a>
        </div>

        <asp:Repeater ID="rptHomestay"
            runat="server">

            <HeaderTemplate>
                <div class="homestay-grid">
            </HeaderTemplate>

            <ItemTemplate>

                <div class="homestay-card">

                    <div class="homestay-image">
                        <img src='<%# ResolveUrl(
                            Convert.ToString(Eval("AnhDaiDien"))
                        ) %>'
                             alt="Homestay"
                             onerror="this.src='https://placehold.co/600x400?text=Homestay'" />
                    </div>

                    <div class="homestay-info">

                        <span class="homestay-location">
                            <%#: Eval("KhuVuc") %>
                        </span>

                        <h3><%#: Eval("TenHomestay") %></h3>

                        <p>
                            <%#: Eval("DiaChi") %>
                        </p>

                        <div class="homestay-bottom">
                            <div>
                                <strong>
                                    <%# Eval("GiaMoiDem", "{0:N0}") %> đ
                                </strong>
                                <span>/ đêm</span>
                            </div>

                            <a href='<%# ResolveUrl(
                                "~/Pages/ChiTiet.aspx?id="
                                + Eval("MaHomestay")
                            ) %>'>
                                Xem chi tiết
                            </a>
                        </div>

                    </div>

                </div>

            </ItemTemplate>

            <FooterTemplate>
                </div>
            </FooterTemplate>

        </asp:Repeater>

        <asp:Literal ID="litPhanTrang" runat="server" />

        <asp:Panel ID="pnlKhongCoHomestay"
            runat="server"
            Visible="false"
            CssClass="empty-homestay">

            Hiện chưa có Homestay nào để hiển thị.

        </asp:Panel>

    </section>

    <!-- BENEFITS -->
    <section class="home-section benefit-grid">
        <div class="benefit-card">
            <span class="benefit-icon"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></svg></span>
            <div>
                <h3>Xem trước khi chọn</h3>
                <p>Hình ảnh, giá, sức chứa và tiện nghi nằm ngay trong trang chi tiết.</p>
            </div>
        </div>
        <div class="benefit-card">
            <span class="benefit-icon"><svg viewBox="0 0 24 24" aria-hidden="true"><rect x="3" y="5" width="18" height="14" rx="2"/><path d="M3 10h18M7 15h4"/></svg></span>
            <div>
                <h3>Thanh toán linh hoạt</h3>
                <p>Chọn trả bằng mã QR hoặc thanh toán COD.</p>
            </div>
        </div>
        <div class="benefit-card">
            <span class="benefit-icon"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 3l2.7 5.6 6.1.9-4.4 4.3 1 6.1-5.4-2.9-5.4 2.9 1-6.1-4.4-4.3 6.1-.9z"/></svg></span>
            <div>
                <h3>Đánh giá từ khách đã ở</h3>
                <p>Đọc nhận xét của người đã lưu trú trước khi đặt.</p>
            </div>
        </div>
    </section>

</asp:Content>
