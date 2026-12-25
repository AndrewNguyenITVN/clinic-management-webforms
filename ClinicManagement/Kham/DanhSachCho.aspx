<%@ Page Title="Danh sách chờ khám" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DanhSachCho.aspx.cs" Inherits="ClinicManagement.Kham.DanhSachCho" %>
<%@ Import Namespace="ClinicManagement.Infrastructure" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-3">
        <h1 class="h3 mb-0">Danh sách chờ khám</h1>
        <a class="btn btn-outline-secondary" runat="server" href="~/Kham/DanhSachCho">Làm mới</a>
    </div>

    <p class="text-muted"><asp:Literal ID="litTomTat" runat="server" Mode="Encode" /></p>

    <div class="table-responsive bg-white shadow-sm rounded">
        <asp:GridView ID="grvDanhSach" runat="server" AutoGenerateColumns="false" ItemType="ClinicManagement.Models.LuotKhamChiTiet"
            OnRowCreated="grvDanhSach_RowCreated" OnRowCommand="grvDanhSach_RowCommand"
            CssClass="table table-hover align-middle mb-0" GridLines="None"
            EmptyDataText="Hôm nay không còn ai chờ khám.">
            <EmptyDataRowStyle CssClass="text-center text-muted" />
            <Columns>
                <%-- Cột Khoa phải đứng đầu: code-behind ẩn cột này với bác sĩ --%>
                <asp:BoundField DataField="TenKhoa" HeaderText="Khoa" />
                <asp:BoundField DataField="SoThuTu" HeaderText="Số" ItemStyle-CssClass="fs-5 fw-semibold" />
                <asp:TemplateField HeaderText="Bệnh nhân">
                    <ItemTemplate>
                        <%#: Item.HoTenBenhNhan %>
                        <div class="text-muted small"><%#: Item.MaBN %></div>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tuổi">
                    <ItemTemplate><%#: DinhDang.TinhTuoi(Item.NgaySinh, DateTime.Today) %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="GioiTinh" HeaderText="Giới tính" />
                <asp:BoundField DataField="LyDoKham" HeaderText="Lý do khám" />
                <asp:BoundField DataField="TenBacSi" HeaderText="Bác sĩ" NullDisplayText="Chưa phân" />
                <asp:BoundField DataField="TenTrangThai" HeaderText="Trạng thái" />
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemStyle CssClass="text-nowrap" />
                    <ItemTemplate>
                        <%-- Gọi khám làm thay đổi dữ liệu nên dùng nút (POST), không dùng đường dẫn (GET) --%>
                        <asp:Button ID="btnGoiKham" runat="server" Text="Gọi khám" CssClass="btn btn-sm btn-primary" ViewStateMode="Enabled"
                            CommandName="GoiKham" CommandArgument="<%# Item.LuotKhamId %>" Visible="<%# DuocGoi(Item) %>" />
                        <a class="btn btn-sm btn-outline-primary" runat="server" visible="<%# !DuocGoi(Item) %>"
                            href='<%# "~/Kham/KhamBenh?id=" + Item.LuotKhamId %>'><%#: LaBacSiDangKham(Item) ? "Tiếp tục khám" : "Xem" %></a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
