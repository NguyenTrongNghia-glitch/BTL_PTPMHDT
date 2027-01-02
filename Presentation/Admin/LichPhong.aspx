<%@ Page Title="Lịch phòng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="LichPhong.aspx.cs" Inherits="Presentation.Admin.LichPhong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="<%= ResolveUrl("~/Admin/m4.css") %>?v=<%= System.IO.File.GetLastWriteTime(Server.MapPath("~/Admin/m4.css")).Ticks %>" rel="stylesheet" />

    <div id="m4" class="m4" data-page="calendar">
        <div id="m4Main"></div>
        <div id="appModal" class="fixed inset-0 bg-slate-900/40 backdrop-blur-[2px] z-50 hidden items-center justify-center p-4 no-print" onclick="if(event.target===this) closeModal()">
            <div id="appModalContent" class="bg-white rounded-2xl border border-line shadow-2xl w-full max-w-lg overflow-hidden max-h-[90vh] flex flex-col"></div>
        </div>
        <div id="toastContainer" class="fixed bottom-5 right-5 z-[60] flex flex-col gap-2 max-w-sm no-print"></div>
    </div>

    <script src="<%= ResolveUrl("~/Admin/m4.js") %>?v=<%= System.IO.File.GetLastWriteTime(Server.MapPath("~/Admin/m4.js")).Ticks %>"></script>
</asp:Content>
