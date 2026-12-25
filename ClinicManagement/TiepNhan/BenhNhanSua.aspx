<%@ Page Title="Bệnh nhân" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BenhNhanSua.aspx.cs" Inherits="ClinicManagement.TiepNhan.BenhNhanSua" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3"><%: Page.Title %></h1>

    <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnLuu" CssClass="card border-0 shadow-sm">
        <div class="card-body p-4">
            <asp:Panel ID="pnlMaBN" runat="server" Visible="false" CssClass="mb-3 text-muted">
                Mã bệnh nhân: <strong><asp:Literal ID="litMaBN" runat="server" Mode="Encode" /></strong>
            </asp:Panel>

            <div class="row g-3">
                <div class="col-md-8">
                    <asp:Label runat="server" AssociatedControlID="txtHoTen" CssClass="form-label">Họ tên <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvHoTen" runat="server" ControlToValidate="txtHoTen"
                        ErrorMessage="Vui lòng nhập họ tên." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="ddlGioiTinh" CssClass="form-label">Giới tính <span class="text-danger">*</span></asp:Label>
                    <asp:DropDownList ID="ddlGioiTinh" runat="server" CssClass="form-select">
                        <asp:ListItem Value="" Text="-- Chọn --" />
                        <asp:ListItem Value="Nam" Text="Nam" />
                        <asp:ListItem Value="Nữ" Text="Nữ" />
                        <asp:ListItem Value="Khác" Text="Khác" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvGioiTinh" runat="server" ControlToValidate="ddlGioiTinh"
                        ErrorMessage="Vui lòng chọn giới tính." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtNgaySinh" CssClass="form-label">Ngày sinh <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtNgaySinh" runat="server" CssClass="form-control" MaxLength="10" placeholder="dd/MM/yyyy" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvNgaySinh" runat="server" ControlToValidate="txtNgaySinh"
                        ErrorMessage="Vui lòng nhập ngày sinh." CssClass="text-danger small" Display="Dynamic" />
                    <%-- Khoảng ngày cho phép được gán trong code-behind, vì ngày lớn nhất là hôm nay --%>
                    <asp:RangeValidator ID="rgvNgaySinh" runat="server" ControlToValidate="txtNgaySinh" Type="Date"
                        ErrorMessage="Ngày sinh không đúng. Nhập dạng 05/03/1990, từ năm 1900 và không sau hôm nay."
                        CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtSoDienThoai" CssClass="form-label">Số điện thoại <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" MaxLength="10" placeholder="0901234567" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvSoDienThoai" runat="server" ControlToValidate="txtSoDienThoai"
                        ErrorMessage="Vui lòng nhập số điện thoại." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revSoDienThoai" runat="server" ControlToValidate="txtSoDienThoai"
                        ErrorMessage="Số di động gồm 10 chữ số, bắt đầu bằng 03, 05, 07, 08 hoặc 09." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-8">
                    <asp:Label runat="server" AssociatedControlID="txtDiaChi" CssClass="form-label">Địa chỉ</asp:Label>
                    <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control" MaxLength="200" autocomplete="off" />
                </div>
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtSoTheBHYT" CssClass="form-label">Số thẻ BHYT</asp:Label>
                    <asp:TextBox ID="txtSoTheBHYT" runat="server" CssClass="form-control" MaxLength="15" autocomplete="off" />
                    <asp:RegularExpressionValidator ID="revSoTheBHYT" runat="server" ControlToValidate="txtSoTheBHYT"
                        ErrorMessage="Số thẻ gồm 2 chữ và 13 số, hoặc 10 số." CssClass="text-danger small" Display="Dynamic" />
                </div>
            </div>

            <asp:Panel ID="pnlTrungSo" runat="server" Visible="false" CssClass="alert alert-warning mt-4 mb-0" role="alert">
                <p class="mb-2">
                    Số điện thoại này đang được dùng bởi:
                    <strong><asp:Literal ID="litTrungSo" runat="server" Mode="Encode" EnableViewState="false" /></strong>.
                    Nếu là người nhà dùng chung số thì bấm Vẫn lưu.
                </p>
                <asp:Button ID="btnVanLuu" runat="server" Text="Vẫn lưu" CssClass="btn btn-warning btn-sm" OnClick="btnVanLuu_Click" />
            </asp:Panel>

            <div class="mt-4">
                <asp:Button ID="btnLuu" runat="server" Text="Lưu" CssClass="btn btn-primary" OnClick="btnLuu_Click" />
                <a class="btn btn-outline-secondary" runat="server" href="~/TiepNhan/BenhNhan">Quay lại danh sách</a>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
