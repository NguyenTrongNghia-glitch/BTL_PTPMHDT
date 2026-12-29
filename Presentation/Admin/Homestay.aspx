<%@ Page Title="Homestay" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Homestay.aspx.cs" Inherits="Presentation.Admin.Homestay" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="hs-bar">
        <asp:TextBox ID="txtTim" runat="server" CssClass="hs-tim" placeholder="Tên, khu vực hoặc loại homestay" />
        <asp:DropDownList ID="ddlTrangThai" runat="server" onchange="document.querySelector('.hs-loc').click()">
            <asp:ListItem Value="" Text="Tất cả trạng thái" />
            <asp:ListItem Value="1" Text="Đang hoạt động" />
            <asp:ListItem Value="0" Text="Tạm ngừng" />
        </asp:DropDownList>
        <asp:Button ID="btnLoc" runat="server" Text="Tìm" CssClass="hs-loc" OnClick="btnLoc_Click" />
        <span class="hs-dem"><asp:Literal ID="litDem" runat="server" EnableViewState="false" /></span>
        <a class="hs-them" href="<%= ResolveUrl("~/Admin/HomestaySua.aspx") %>">+ Thêm homestay</a>
    </div>

    <div class="hs-grid">
        <asp:Repeater ID="rpt" runat="server" EnableViewState="false">
            <ItemTemplate>
                <article class="hs-card">
                    <div class="hs-anh">
                        <span>Chưa có ảnh</span>
                        <img src="<%#: Anh(Container.DataItem) %>" alt="<%#: Eval("TenHomestay") %>" onerror="this.remove()" />
                    </div>
                    <div class="hs-than">
                        <h3 title="<%#: Eval("TenHomestay") %>"><%#: Eval("TenHomestay") %></h3>
                        <p><%#: Eval("LoaiHomestay.TenLoai") %>, <%#: Eval("KhuVuc") %></p>
                        <div class="hs-gia">
                            <span><b><%#: Tien(Eval("GiaMoiDem")) %></b> / đêm</span>
                            <span class="tag <%# (bool)Eval("TrangThai") ? "c2" : "c3" %>"><%# (bool)Eval("TrangThai") ? "Đang hoạt động" : "Tạm ngừng" %></span>
                        </div>
                        <div class="hs-nut">
                            <a href="<%= ResolveUrl("~/Admin/HomestaySua.aspx") %>?id=<%# Eval("MaHomestay") %>">Sửa</a>
                            <button type="button" class="hs-xoa" data-ma="<%# Eval("MaHomestay") %>" data-ten="<%#: Eval("TenHomestay") %>"
                                data-codon="<%# CoDonDat(Eval("MaHomestay")) %>" onclick="moXoa(this)">Xóa</button>
                        </div>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:Panel ID="pnlTrong" runat="server" Visible="false" CssClass="hs-trong" EnableViewState="false">
        <b>Không tìm thấy homestay phù hợp</b>
        <p>Thử đổi từ khóa hoặc trạng thái.</p>
        <a class="btn" href="<%= ResolveUrl("~/Admin/Homestay.aspx") %>">Đặt lại bộ lọc</a>
    </asp:Panel>

    <asp:Literal ID="litPhanTrang" runat="server" EnableViewState="false" />

    <dialog id="dlgXoa" class="hs-dlg">
        <h3 id="dlgTieuDe"></h3>
        <p id="dlgNoiDung"></p>
        <asp:HiddenField ID="hfMa" runat="server" />
        <div>
            <button type="button" onclick="document.getElementById('dlgXoa').close()">Giữ lại</button>
            <a class="btn" id="dlgSua">Mở trang sửa</a>
            <asp:Button ID="btnXoa" runat="server" Text="Xóa homestay" CssClass="hs-xacnhan" OnClick="btnXoa_Click" />
        </div>
    </dialog>

    <asp:Panel ID="pnlToast" runat="server" Visible="false" CssClass="hs-toast" EnableViewState="false">
        <asp:Literal ID="litToast" runat="server" EnableViewState="false" />
    </asp:Panel>

    <script>
        function moXoa(nut) {
            var coDon = nut.getAttribute('data-codon') === 'True';
            var ten = nut.getAttribute('data-ten');
            document.getElementById('<%= hfMa.ClientID %>').value = nut.getAttribute('data-ma');
            document.getElementById('dlgTieuDe').textContent = coDon ? 'Không thể xóa homestay' : 'Xóa homestay?';
            document.getElementById('dlgNoiDung').textContent = coDon
                ? ten + ' đã có đơn đặt phòng. Bạn có thể vào trang sửa và bỏ chọn "Đang hoạt động" để tạm ngừng.'
                : ten + ' cùng ảnh và đánh giá sẽ bị xóa hẳn.';
            document.getElementById('<%= btnXoa.ClientID %>').style.display = coDon ? 'none' : '';
            var sua = document.getElementById('dlgSua');
            sua.style.display = coDon ? '' : 'none';
            sua.href = '<%= ResolveUrl("~/Admin/HomestaySua.aspx") %>?id=' + nut.getAttribute('data-ma');
            document.getElementById('dlgXoa').showModal();
        }
        var toast = document.querySelector('.hs-toast');
        if (toast) setTimeout(function () { toast.style.display = 'none'; }, 4000);
    </script>
</asp:Content>
