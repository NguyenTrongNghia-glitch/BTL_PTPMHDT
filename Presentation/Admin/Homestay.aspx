<%@ Page Title="Homestay" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Homestay.aspx.cs" Inherits="Presentation.Admin.Homestay" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <p><asp:Label ID="lblLoi" runat="server" ForeColor="#b42318" EnableViewState="false" /></p>
    <div class="row">
        <input type="text" placeholder="Tìm homestay..." oninput="var t=this.value.toLowerCase();document.querySelectorAll('.hs').forEach(function(e){e.style.display=e.textContent.toLowerCase().indexOf(t)<0?'none':''})" onkeydown="return event.key!=='Enter'" />
        <a class="btn" href="<%= ResolveUrl("~/Admin/HomestaySua.aspx") %>">+ Thêm homestay</a>
    </div>
    <div class="grid">
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <div class="box hs">
                    <img src="<%#: Anh(Container.DataItem) %>" alt="" style="width:100%;height:160px;object-fit:cover;border-radius:10px" />
                    <h3><%#: Eval("TenHomestay") %></h3>
                    <p><%#: Eval("LoaiHomestay.TenLoai") %>, <%#: Eval("KhuVuc") %></p>
                    <p><b><%# Eval("GiaMoiDem", "{0:N0}") %> đ</b> / đêm</p>
                    <p><span class="tag <%# (bool)Eval("TrangThai") ? "c2" : "c3" %>"><%# (bool)Eval("TrangThai") ? "Đang hoạt động" : "Tạm ngừng" %></span></p>
                    <a class="btn" href='HomestaySua.aspx?id=<%# Eval("MaHomestay") %>'>Sửa</a>
                    <asp:LinkButton runat="server" CssClass="btn" CommandName="xoa" CommandArgument='<%# Eval("MaHomestay") %>'
                        OnClientClick="return confirm('Xóa hẳn homestay này?');">Xóa</asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
