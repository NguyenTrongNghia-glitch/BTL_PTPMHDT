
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

    <link href="<%= ResolveUrl("~/Css/home.css") %>"
          rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content3"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <!-- HERO -->
    <section class="hero">
        <div class="hero-overlay"></div>

        <div class="hero-container">

            <div class="hero-content">
                <span class="hero-tag">
                    ✦ TRẢI NGHIỆM NGHỈ DƯỠNG ĐẲNG CẤP
                </span>

                <h1>
                    Tìm nơi nghỉ dưỡng
                    <span>hoàn hảo</span>
                    cho hành trình của bạn
                </h1>

                <p>
                    Khám phá những Homestay tuyệt đẹp,
                    tận hưởng không gian riêng và tạo
                    nên những kỷ niệm đáng nhớ.
                </p>

                <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>"
                   class="hero-button">
                    Khám phá ngay
                    <span>→</span>
                </a>
            </div>

        </div>

        <div class="hero-bottom">
            <div>
                <strong>500+</strong>
                <span>Homestay chất lượng</span>
            </div>

            <div>
                <strong>10K+</strong>
                <span>Khách hàng hài lòng</span>
            </div>

            <div>
                <strong>50+</strong>
                <span>Điểm đến hấp dẫn</span>
            </div>
        </div>
    </section>

    <!-- SEARCH -->
    <section class="search-wrapper">
        <div class="search-box">

            <div class="search-item">
                <span>⌖</span>
                <div>
                    <label>ĐIỂM ĐẾN</label>
                    <asp:TextBox ID="txtDiaDiem"
                        runat="server"
                        placeholder="Bạn muốn đi đâu?" />
                </div>
            </div>

            <div class="search-divider"></div>

            <div class="search-item">
                <span>▣</span>
                <div>
                    <label>NHẬN PHÒNG</label>
                    <asp:TextBox ID="txtNgayNhan"
                        runat="server"
                        TextMode="Date" />
                </div>
            </div>

            <div class="search-divider"></div>

            <div class="search-item">
                <span>▣</span>
                <div>
                    <label>TRẢ PHÒNG</label>
                    <asp:TextBox ID="txtNgayTra"
                        runat="server"
                        TextMode="Date" />
                </div>
            </div>

            <div class="search-divider"></div>

            <div class="search-item">
                <span>♙</span>
                <div>
                    <label>SỐ KHÁCH</label>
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

    <!-- CATEGORY -->
    <section class="home-section">
        <div class="section-heading">
            <div>
                <span class="section-subtitle">KHÁM PHÁ THEO PHONG CÁCH</span>
                <h2>Điểm đến dành cho bạn</h2>
                <p>Lựa chọn không gian nghỉ dưỡng phù hợp với chuyến đi.</p>
            </div>
        </div>

        <div class="category-grid">

            <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>"
               class="category-card category-one">
                <div>
                    <span>01</span>
                    <h3>Homestay</h3>
                    <p>Ấm cúng và gần gũi</p>
                </div>
            </a>

            <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>"
               class="category-card category-two">
                <div>
                    <span>02</span>
                    <h3>Villa</h3>
                    <p>Không gian riêng tư</p>
                </div>
            </a>

            <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>"
               class="category-card category-three">
                <div>
                    <span>03</span>
                    <h3>Căn hộ nghỉ dưỡng</h3>
                    <p>Tiện nghi và hiện đại</p>
                </div>
            </a>

        </div>
    </section>

    <!-- FEATURED HOMESTAYS -->
    <section class="home-section featured-section">

        <div class="section-heading heading-row">
            <div>
                <span class="section-subtitle">LỰA CHỌN NỔI BẬT</span>
                <h2>Homestay được yêu thích</h2>
                <p>Khám phá những không gian nghỉ dưỡng nổi bật.</p>
            </div>

            <a href="<%= ResolveUrl("~/Pages/DanhSach.aspx") %>"
               class="view-all">
                Xem tất cả →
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

                        <span class="image-label">NỔI BẬT</span>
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
                                Chi tiết →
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
    <section class="benefit-section">
        <div class="benefit-content">

            <span class="section-subtitle">VÌ SAO CHỌN CHÚNG TÔI?</span>

            <h2>Đặt phòng dễ dàng,<br />nghỉ dưỡng trọn vẹn</h2>

            <div class="benefit-grid">

                <div>
                    <span>✦</span>
                    <h3>Không gian chất lượng</h3>
                    <p>Thông tin Homestay rõ ràng và hình ảnh trực quan.</p>
                </div>

                <div>
                    <span>✓</span>
                    <h3>Đặt phòng thuận tiện</h3>
                    <p>Quy trình đặt phòng đơn giản, nhanh chóng.</p>
                </div>

                <div>
                    <span>♡</span>
                    <h3>Hỗ trợ khách hàng</h3>
                    <p>Đồng hành cùng bạn trong suốt hành trình.</p>
                </div>

                <div>
                    <span>⌂</span>
                    <h3>Đa dạng lựa chọn</h3>
                    <p>Nhiều loại hình lưu trú cho mọi nhu cầu.</p>
                </div>

            </div>

        </div>
    </section>

</asp:Content>
