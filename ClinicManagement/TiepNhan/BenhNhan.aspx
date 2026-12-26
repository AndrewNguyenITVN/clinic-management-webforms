<%@ Page Title="Bệnh nhân" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BenhNhan.aspx.cs" Inherits="ClinicManagement.TiepNhan.DanhSachBenhNhan" %>
<%@ Import Namespace="ClinicManagement.Infrastructure" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-3">
        <h1 class="h3 mb-0">Bệnh nhân</h1>
        <div>
            <a class="btn btn-outline-success" runat="server" href="~/TiepNhan/DangKyKham">Đăng ký khám</a>
            <a class="btn btn-success" runat="server" href="~/TiepNhan/BenhNhanSua">Thêm bệnh nhân</a>
        </div>
    </div>

    <%-- DefaultButton: nhấn Enter trong ô tìm cũng là bấm nút Tìm --%>
    <asp:Panel ID="pnlTimKiem" runat="server" DefaultButton="btnTim" CssClass="row g-2 mb-3">
        <%-- goi-y-benh-nhan.js: chọn một gợi ý thì điền mã BN rồi bấm nút Tìm --%>
        <div class="col-md-6 col-lg-5">
            <div class="goi-y" data-url="<%: ResolveUrl("~/TiepNhan/BenhNhan.aspx/GoiY") %>" data-nut-tim="#<%: btnTim.ClientID %>">
                <asp:Label runat="server" AssociatedControlID="txtTuKhoa" CssClass="visually-hidden">Từ khóa tìm kiếm</asp:Label>
                <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" MaxLength="100"
                    placeholder="Họ tên, mã BN hoặc số điện thoại" autocomplete="off" />
            </div>
        </div>
        <div class="col-auto">
            <asp:Button ID="btnTim" runat="server" Text="Tìm" CssClass="btn btn-primary" OnClick="btnTim_Click" />
            <asp:Button ID="btnXoaLoc" runat="server" Text="Xóa lọc" CssClass="btn btn-outline-secondary" OnClick="btnXoaLoc_Click" />
        </div>
    </asp:Panel>

    <p class="text-muted"><asp:Literal ID="litKetQua" runat="server" Mode="Encode" /></p>

    <div class="table-responsive bg-white shadow-sm rounded">
        <%-- AllowCustomPaging: mỗi lần chỉ nạp đúng một trang, tổng số dòng báo qua VirtualItemCount --%>
        <asp:GridView ID="grvBenhNhan" runat="server" AutoGenerateColumns="false" ItemType="ClinicManagement.Models.BenhNhan"
            AllowPaging="true" AllowCustomPaging="true" PageSize="20" OnPageIndexChanging="grvBenhNhan_PageIndexChanging"
            CssClass="table table-hover align-middle mb-0" GridLines="None"
            EmptyDataText="Không tìm thấy bệnh nhân phù hợp.">
            <PagerSettings Mode="NumericFirstLast" FirstPageText="Đầu" LastPageText="Cuối" PageButtonCount="7" />
            <PagerStyle CssClass="phan-trang" />
            <EmptyDataRowStyle CssClass="text-center text-muted" />
            <Columns>
                <asp:BoundField DataField="MaBN" HeaderText="Mã BN" />
                <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
                <asp:BoundField DataField="NgaySinh" HeaderText="Ngày sinh" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Tuổi">
                    <ItemTemplate><%#: DinhDang.TinhTuoi(Item.NgaySinh, DateTime.Today) %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Số điện thoại">
                    <ItemTemplate><%#: DinhDang.CheSoDienThoai(Item.SoDienThoai) %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemStyle CssClass="text-nowrap" />
                    <ItemTemplate>
                        <a class="btn btn-sm btn-outline-primary" href="<%#: ResolveUrl("~/TiepNhan/BenhNhanSua?id=" + Item.BenhNhanId) %>">Sửa</a>
                        <a class="btn btn-sm btn-outline-success" href="<%#: ResolveUrl("~/TiepNhan/DangKyKham?benhNhanId=" + Item.BenhNhanId) %>">Đăng ký khám</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <script src="<%: ResolveUrl("~/Scripts/goi-y-benh-nhan.js") %>"></script>

</asp:Content>
