<%@ Page Title="Nhật ký truy cập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NhatKy.aspx.cs" Inherits="ClinicManagement.QuanTri.NhatKy" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3">Nhật ký truy cập</h1>

    <asp:Panel ID="pnlLoc" runat="server" DefaultButton="btnXem" CssClass="row g-2 align-items-end mb-3">
        <div class="col-md-4">
            <asp:Label runat="server" AssociatedControlID="ddlNguoiDung" CssClass="form-label">Người dùng</asp:Label>
            <asp:DropDownList ID="ddlNguoiDung" runat="server" CssClass="form-select" />
        </div>
        <div class="col-6 col-md-3">
            <asp:Label runat="server" AssociatedControlID="txtTuNgay" CssClass="form-label">Từ ngày</asp:Label>
            <asp:TextBox ID="txtTuNgay" runat="server" TextMode="Date" CssClass="form-control" />
        </div>
        <div class="col-6 col-md-3">
            <asp:Label runat="server" AssociatedControlID="txtDenNgay" CssClass="form-label">Đến ngày</asp:Label>
            <asp:TextBox ID="txtDenNgay" runat="server" TextMode="Date" CssClass="form-control" />
        </div>
        <div class="col-auto">
            <asp:Button ID="btnXem" runat="server" Text="Xem" CssClass="btn btn-primary" OnClick="btnXem_Click" />
        </div>
    </asp:Panel>

    <p class="text-muted"><asp:Literal ID="litKetQua" runat="server" Mode="Encode" /></p>

    <div class="table-responsive bg-white shadow-sm rounded">
        <asp:GridView ID="grvNhatKy" runat="server" AutoGenerateColumns="false" ItemType="ClinicManagement.Models.NhatKyTruyCap"
            AllowPaging="true" AllowCustomPaging="true" PageSize="20" OnPageIndexChanging="grvNhatKy_PageIndexChanging"
            CssClass="table table-hover align-middle mb-0" GridLines="None"
            EmptyDataText="Không có dòng nhật ký nào.">
            <PagerSettings Mode="NumericFirstLast" FirstPageText="Đầu" LastPageText="Cuối" PageButtonCount="7" />
            <PagerStyle CssClass="phan-trang" />
            <EmptyDataRowStyle CssClass="text-center text-muted" />
            <Columns>
                <asp:BoundField DataField="ThoiGian" HeaderText="Thời gian" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" ItemStyle-CssClass="text-nowrap" />
                <asp:TemplateField HeaderText="Người dùng">
                    <ItemTemplate><%#: Item.TenDangNhap %> <span class="text-muted">(<%#: Item.HoTenNguoiDung %>)</span></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="HanhDong" HeaderText="Hành động" />
                <asp:BoundField DataField="TenDoiTuong" HeaderText="Bản ghi" />
                <asp:BoundField DataField="DiaChiIP" HeaderText="Địa chỉ IP" />
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
