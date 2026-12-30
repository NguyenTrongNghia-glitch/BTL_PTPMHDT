
<%@ Page Title="Danh sách Homestay"
    Language="C#"
    MasterPageFile="~/MasterPage/Site.Master"
    AutoEventWireup="true"
    CodeBehind="DanhSach.aspx.cs"
    Inherits="Presentation.Pages.DanhSach" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Danh sách Homestay
</asp:Content>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .list-page {
            max-width: 1200px;
            margin: 35px auto 60px;
            padding: 0 20px;
        }

        .list-heading {
            margin-bottom: 25px;
        }

        .list-heading h1 {
            color: #173b57;
            font-size: 30px;
            font-weight: 700;
            margin-bottom: 8px;
        }

        .list-heading p {
            color: #718096;
            margin: 0;
        }

        .search-panel {
            background: #fff;
            border: 1px solid #e6edf2;
            border-radius: 16px;
            padding: 22px;
            margin-bottom: 30px;
            box-shadow: 0 5px 20px rgba(20, 55, 80, .05);
        }

        .search-grid {
            display: grid;
            grid-template-columns: 2fr 1.5fr 1fr 1fr auto;
            gap: 14px;
            align-items: end;
        }

        .search-field label {
            display: block;
            color: #34495e;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .search-input {
            width: 100%;
            height: 44px;
            border: 1px solid #dce5ec;
            border-radius: 9px;
            padding: 0 12px;
            outline: none;
            box-sizing: border-box;
            background: #fff;
        }

        .search-input:focus {
            border-color: #168ac2;
            box-shadow: 0 0 0 3px rgba(22, 138, 194, .1);
        }

        .btn-search {
            height: 44px;
            border: none;
            border-radius: 9px;
            background: #087eaf;
            color: white;
            padding: 0 25px;
            font-weight: 600;
            cursor: pointer;
        }

        .btn-search:hover {
            background: #06678f;
        }

        .result-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 18px;
        }

        .result-heading h2 {
            font-size: 21px;
            color: #173b57;
            margin: 0;
        }

        .homestay-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 24px;
        }

        .homestay-card {
            overflow: hidden;
            background: white;
            border: 1px solid #e8edf1;
            border-radius: 15px;
            box-shadow: 0 5px 18px rgba(20, 55, 80, .06);
            transition: .25s;
        }

        .homestay-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 28px rgba(20, 55, 80, .12);
        }

        .homestay-image {
            width: 100%;
            height: 215px;
            object-fit: cover;
            display: block;
        }

        .homestay-info {
            padding: 18px;
        }

        .homestay-category {
            display: inline-block;
            background: #eaf6fb;
            color: #0784b5;
            font-size: 13px;
            font-weight: 600;
            padding: 5px 10px;
            border-radius: 20px;
        }

        .homestay-name {
            color: #183b55;
            font-size: 19px;
            font-weight: 700;
            margin: 12px 0 9px;
        }

        .homestay-address {
            color: #778899;
            font-size: 14px;
            min-height: 40px;
            margin-bottom: 12px;
        }

        .homestay-details {
            display: flex;
            flex-wrap: wrap;
            gap: 15px;
            color: #637789;
            font-size: 13px;
            padding-bottom: 15px;
            border-bottom: 1px solid #edf1f4;
        }

        .homestay-bottom {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding-top: 15px;
            gap: 10px;
        }

        .homestay-price {
            color: #e36c36;
            font-size: 18px;
            font-weight: 700;
        }

        .homestay-price small {
            color: #8996a2;
            font-size: 12px;
            font-weight: 400;
        }

        .btn-detail {
            background: #087eaf;
            color: white;
            padding: 10px 16px;
            border-radius: 8px;
            text-decoration: none;
            font-size: 13px;
            font-weight: 600;
            white-space: nowrap;
        }

        .btn-detail:hover {
            background: #06678f;
            color: white;
            text-decoration: none;
        }

        .empty-result {
            display: block;
            padding: 45px 20px;
            text-align: center;
            color: #718096;
            background: #f7fafc;
            border-radius: 14px;
            margin-bottom: 20px;
        }

        @media (max-width: 1000px) {
            .search-grid {
                grid-template-columns: 1fr 1fr;
            }

            .homestay-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 600px) {
            .homestay-grid,
            .search-grid {
                grid-template-columns: 1fr;
            }

            .list-heading h1 {
                font-size: 25px;
            }

            .result-heading {
                flex-direction: column;
                align-items: flex-start;
                gap: 8px;
            }
        }

        .category-tabs {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 22px;
        }

        .category-tab {
            padding: 8px 18px;
            border-radius: 20px;
            border: 1px solid #cfe3f1;
            color: #176b9f;
            transition: background-color .2s, color .2s;
        }

        .category-tab:hover {
            background: #eef7fd;
        }

        .category-tab.active {
            background: #2589c7;
            color: #fff;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="list-page">

        <div class="list-heading">
            <h1>Khám phá Homestay</h1>
            <p>Tìm không gian nghỉ dưỡng phù hợp cho chuyến đi của bạn.</p>
        </div>

        <!-- BỘ LỌC HOMESTAY -->
        <div class="search-panel">

            <div class="search-grid">

                <!-- Tìm theo tên hoặc khu vực -->
                <div class="search-field">
                    <label>Tìm kiếm homestay</label>

                    <asp:TextBox
                        ID="txtTuKhoa"
                        runat="server"
                        CssClass="search-input"
                        placeholder="Nhập tên hoặc khu vực..." />
                </div>

                <!-- Lọc danh mục -->
                <div class="search-field">
                    <label>Danh mục homestay</label>

                    <asp:DropDownList
                        ID="ddlDanhMuc"
                        runat="server"
                        CssClass="search-input">
                    </asp:DropDownList>
                </div>

                <!-- Giá từ -->
                <div class="search-field">
                    <label>Giá từ (VNĐ/đêm)</label>

                    <asp:TextBox
                        ID="txtGiaTu"
                        runat="server"
                        CssClass="search-input"
                        TextMode="Number"
                        placeholder="500000" />
                </div>

                <!-- Giá đến -->
                <div class="search-field">
                    <label>Giá đến (VNĐ/đêm)</label>

                    <asp:TextBox
                        ID="txtGiaDen"
                        runat="server"
                        CssClass="search-input"
                        TextMode="Number"
                        placeholder="2000000" />
                </div>

                <!-- Nút tìm kiếm -->
                <div>
                    <asp:Button
                        ID="btnTimKiem"
                        runat="server"
                        Text="Tìm kiếm"
                        CssClass="btn-search"
                        OnClick="BtnTimKiem_Click" />
                </div>

            </div>
        </div>

        <!-- NHÓM THEO DANH MỤC -->
        <nav class="category-tabs">
            <%= TaoTabDanhMuc() %>
        </nav>

        <!-- KẾT QUẢ -->
        <div class="result-heading">

            <h2>Danh sách Homestay</h2>

            <asp:Label
                ID="lblSoLuong"
                runat="server" />

        </div>

        <!-- KHÔNG CÓ KẾT QUẢ -->
        <asp:Label
            ID="lblThongBao"
            runat="server"
            CssClass="empty-result"
            Visible="false" />

        <!-- DANH SÁCH HOMESTAY -->
        <div class="homestay-grid">

            <asp:Repeater
                ID="rptHomestay"
                runat="server">

                <ItemTemplate>

                    <div class="homestay-card">

                        <img
                            class="homestay-image"
                            src='<%# ResolveUrl(LayAnh(Eval("AnhDaiDien"))) %>'
                            alt="Ảnh Homestay" />

                        <div class="homestay-info">

                            <!-- TÊN DANH MỤC -->
                            <div class="homestay-category">
                                <%#: Eval("TenLoai") %>
                            </div>

                            <!-- TÊN HOMESTAY -->
                            <div class="homestay-name">
                                <%#: Eval("TenHomestay") %>
                            </div>

                            <!-- ĐỊA CHỈ -->
                            <div class="homestay-address">
                                <%#: Eval("DiaChi") %>
                            </div>

                            <!-- THÔNG TIN -->
                            <div class="homestay-details">

                                <span>
                                    👥 <%#: Eval("SoLuongKhach") %> khách
                                </span>

                                <span>
                                    🛏 <%#: Eval("SoPhongNgu") %> phòng ngủ
                                </span>

                                <span>
                                    🚿 <%#: Eval("SoPhongTam") %> phòng tắm
                                </span>

                            </div>

                            <!-- GIÁ VÀ CHI TIẾT -->
                            <div class="homestay-bottom">

                                <div class="homestay-price">

                                    <%# string.Format(
                                        "{0:N0}",
                                        Eval("GiaMoiDem")
                                    ) %> đ

                                    <small>/ đêm</small>

                                </div>

                                <a
                                    class="btn-detail"
                                    href='<%# ResolveUrl(
                                        "~/Pages/ChiTiet.aspx?id="
                                        + Eval("MaHomestay")
                                    ) %>'>

                                    Xem chi tiết

                                </a>

                            </div>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

        <!-- PHÂN TRANG -->
        <asp:Literal
            ID="litPhanTrang"
            runat="server" />

    </div>

</asp:Content>
