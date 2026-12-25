<%@ Page Title="Đăng ký khám" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKyKham.aspx.cs" Inherits="ClinicManagement.TiepNhan.DangKyKham" %>
<%@ Import Namespace="ClinicManagement.Infrastructure" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3">Đăng ký khám</h1>

    <asp:Panel ID="pnlForm" runat="server">
        <%-- In thẳng ra HTML thay vì dùng Label, để thông tin bệnh nhân không nằm trong ViewState --%>
        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body p-4">
                <h2 class="h5 mb-3"><%: BenhNhanDangKy.HoTen %> <span class="text-muted fw-normal">(<%: BenhNhanDangKy.MaBN %>)</span></h2>
                <div class="row g-3">
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Ngày sinh</div>
                        <%: BenhNhanDangKy.NgaySinh.ToString("dd/MM/yyyy") %> (<%: DinhDang.TinhTuoi(BenhNhanDangKy.NgaySinh, DateTime.Today) %> tuổi)
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Giới tính</div>
                        <%: BenhNhanDangKy.GioiTinh %>
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Số điện thoại</div>
                        <%: DinhDang.CheSoDienThoai(BenhNhanDangKy.SoDienThoai) %>
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Số thẻ BHYT</div>
                        <%: BenhNhanDangKy.SoTheBHYT ?? "Không có" %>
                    </div>
                </div>
            </div>
        </div>

        <div class="card border-0 shadow-sm">
            <div class="card-body p-4">
                <div class="row g-3">
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="ddlKhoa" CssClass="form-label">Khoa <span class="text-danger">*</span></asp:Label>
                        <%-- AutoPostBack: chọn khoa là trang tự gửi về server để nạp bác sĩ của khoa đó --%>
                        <asp:DropDownList ID="ddlKhoa" runat="server" CssClass="form-select" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlKhoa_SelectedIndexChanged" />
                        <asp:RequiredFieldValidator ID="rfvKhoa" runat="server" ControlToValidate="ddlKhoa"
                            ErrorMessage="Vui lòng chọn khoa." CssClass="text-danger small" Display="Dynamic" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="ddlBacSi" CssClass="form-label">Bác sĩ</asp:Label>
                        <asp:DropDownList ID="ddlBacSi" runat="server" CssClass="form-select" />
                    </div>
                    <div class="col-12">
                        <asp:Label runat="server" AssociatedControlID="txtLyDoKham" CssClass="form-label">Lý do khám <span class="text-danger">*</span></asp:Label>
                        <asp:TextBox ID="txtLyDoKham" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                        <asp:RequiredFieldValidator ID="rfvLyDoKham" runat="server" ControlToValidate="txtLyDoKham"
                            ErrorMessage="Vui lòng nhập lý do khám." CssClass="text-danger small" Display="Dynamic" />
                    </div>
                </div>

                <div class="mt-4">
                    <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký" CssClass="btn btn-primary" OnClick="btnDangKy_Click" />
                    <a class="btn btn-outline-secondary" runat="server" href="~/TiepNhan/BenhNhan">Quay lại danh sách</a>
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
