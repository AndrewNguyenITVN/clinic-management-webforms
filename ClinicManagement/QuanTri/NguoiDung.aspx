<%@ Page Title="Người dùng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NguoiDung.aspx.cs" Inherits="ClinicManagement.QuanTri.QuanLyNguoiDung" %>
<%@ Import Namespace="ClinicManagement.Models" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3">Người dùng</h1>

    <%-- EnableViewState="false": mật khẩu chỉ có trong đúng lần trả lời này, không nằm trong ViewState --%>
    <asp:Panel ID="pnlMatKhau" runat="server" Visible="false" EnableViewState="false" CssClass="alert alert-success" role="alert">
        Mật khẩu của <strong><asp:Literal ID="litTenDangNhap" runat="server" Mode="Encode" EnableViewState="false" /></strong>:
        <code class="fs-5 user-select-all ms-1"><asp:Literal ID="litMatKhau" runat="server" Mode="Encode" EnableViewState="false" /></code>
        <div class="small mt-1">Chỉ hiện một lần này. Hãy chép lại và đưa riêng cho người dùng.</div>
    </asp:Panel>

    <asp:Panel ID="pnlThem" runat="server" DefaultButton="btnThem" CssClass="card border-0 shadow-sm mb-3">
        <div class="card-body p-4">
            <h2 class="h5 mb-3">Thêm người dùng</h2>
            <div class="row g-3">
                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtTenDangNhap" CssClass="form-label">Tên đăng nhập <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" MaxLength="50" placeholder="bsnoi3" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvTenDangNhap" runat="server" ControlToValidate="txtTenDangNhap" ValidationGroup="ThemNguoiDung"
                        ErrorMessage="Vui lòng nhập tên đăng nhập." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revTenDangNhap" runat="server" ControlToValidate="txtTenDangNhap" ValidationGroup="ThemNguoiDung"
                        ErrorMessage="Từ 3 ký tự, bắt đầu bằng chữ, chỉ gồm chữ không dấu, số, dấu chấm và gạch dưới." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtHoTen" CssClass="form-label">Họ tên <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvHoTen" runat="server" ControlToValidate="txtHoTen" ValidationGroup="ThemNguoiDung"
                        ErrorMessage="Vui lòng nhập họ tên." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="ddlVaiTro" CssClass="form-label">Vai trò <span class="text-danger">*</span></asp:Label>
                    <%-- AutoPostBack: chọn Bác sĩ thì hiện thêm ô Khoa --%>
                    <asp:DropDownList ID="ddlVaiTro" runat="server" CssClass="form-select" AutoPostBack="true" CausesValidation="false"
                        OnSelectedIndexChanged="ddlVaiTro_SelectedIndexChanged" />
                    <asp:RequiredFieldValidator ID="rfvVaiTro" runat="server" ControlToValidate="ddlVaiTro" ValidationGroup="ThemNguoiDung"
                        ErrorMessage="Vui lòng chọn vai trò." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <asp:Panel ID="pnlKhoa" runat="server" Visible="false" CssClass="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="ddlKhoa" CssClass="form-label">Khoa <span class="text-danger">*</span></asp:Label>
                    <asp:DropDownList ID="ddlKhoa" runat="server" CssClass="form-select" />
                    <asp:RequiredFieldValidator ID="rfvKhoa" runat="server" ControlToValidate="ddlKhoa" ValidationGroup="ThemNguoiDung"
                        ErrorMessage="Vui lòng chọn khoa." CssClass="text-danger small" Display="Dynamic" />
                </asp:Panel>
            </div>
            <div class="mt-3">
                <asp:Button ID="btnThem" runat="server" Text="Thêm người dùng" CssClass="btn btn-success" OnClick="btnThem_Click" ValidationGroup="ThemNguoiDung" />
                <span class="text-muted small ms-2">Hệ thống tự sinh mật khẩu.</span>
            </div>
        </div>
    </asp:Panel>

    <div class="table-responsive bg-white shadow-sm rounded">
        <asp:GridView ID="grvNguoiDung" runat="server" AutoGenerateColumns="false" ItemType="ClinicManagement.Models.NguoiDung" DataKeyNames="NguoiDungId,TenDangNhap"
            OnRowCommand="grvNguoiDung_RowCommand" CssClass="table table-hover align-middle mb-0" GridLines="None">
            <Columns>
                <asp:BoundField DataField="TenDangNhap" HeaderText="Tên đăng nhập" />
                <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
                <asp:TemplateField HeaderText="Vai trò">
                    <ItemTemplate><%#: VaiTro.LayTenHienThi(Item.TenVaiTro) %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TenKhoa" HeaderText="Khoa" />
                <asp:TemplateField HeaderText="Trạng thái">
                    <ItemTemplate><span class="badge <%# LayLopTrangThai(Item) %>"><%#: LayTenTrangThai(Item) %></span></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemStyle CssClass="text-nowrap" />
                    <ItemTemplate>
                        <%-- Không có nút trên dòng của chính mình. Service cũng chặn, phòng khi yêu cầu bị gửi thẳng --%>
                        <asp:PlaceHolder runat="server" Visible="<%# !LaChinhMinh(Item) %>">
                            <asp:Button runat="server" Visible="<%# Item.DangHoatDong %>" CommandName="Khoa" CommandArgument="<%# Container.DataItemIndex %>" Text="Khóa"
                                CausesValidation="false" CssClass="btn btn-sm btn-outline-danger me-1"
                                OnClientClick="if (!confirm('Khóa tài khoản này? Nếu đang đăng nhập, người đó bị đăng xuất ngay.')) return false;" />
                            <asp:Button runat="server" Visible="<%# !Item.DangHoatDong %>" CommandName="MoKhoa" CommandArgument="<%# Container.DataItemIndex %>" Text="Mở khóa"
                                CausesValidation="false" CssClass="btn btn-sm btn-outline-success me-1" />
                            <asp:Button runat="server" CommandName="DatLaiMatKhau" CommandArgument="<%# Container.DataItemIndex %>" Text="Đặt lại mật khẩu"
                                CausesValidation="false" CssClass="btn btn-sm btn-outline-secondary"
                                OnClientClick="if (!confirm('Đặt lại mật khẩu? Mật khẩu cũ không dùng được nữa.')) return false;" />
                        </asp:PlaceHolder>
                        <asp:PlaceHolder runat="server" Visible="<%# LaChinhMinh(Item) %>"><span class="text-muted small">Tài khoản của bạn</span></asp:PlaceHolder>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
