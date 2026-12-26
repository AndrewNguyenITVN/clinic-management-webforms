<%@ Page Title="Đăng ký khám" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKyKham.aspx.cs" Inherits="ClinicManagement.TiepNhan.DangKyKham" %>
<%@ Import Namespace="ClinicManagement.Infrastructure" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3">Đăng ký khám</h1>

    <%-- Hiện khi chưa chọn bệnh nhân. Ô này là thẻ HTML thường, không có name nên không được gửi khi postback --%>
    <asp:Panel ID="pnlChonBenhNhan" runat="server" Visible="false">
        <div class="card border-0 shadow-sm">
            <div class="card-body p-4">
                <%-- goi-y-benh-nhan.js: chọn một gợi ý thì mở trang data-mo-trang kèm mã của người đó --%>
                <div class="goi-y" data-url="<%: ResolveUrl("~/TiepNhan/BenhNhan.aspx/GoiY") %>" data-mo-trang="<%: ResolveUrl("~/TiepNhan/DangKyKham?benhNhanId=") %>">
                    <label for="txtTimBenhNhan" class="form-label">Tìm bệnh nhân</label>
                    <input type="text" id="txtTimBenhNhan" class="form-control" maxlength="100"
                        placeholder="Họ tên, mã BN hoặc số điện thoại" autocomplete="off" autofocus />
                </div>
                <div class="form-text">Gõ từ 2 ký tự rồi chọn trong danh sách gợi ý. Chưa có hồ sơ thì
                    <a runat="server" href="~/TiepNhan/BenhNhanSua">thêm bệnh nhân</a> trước.</div>
            </div>
        </div>
        <script src="<%: ResolveUrl("~/Scripts/goi-y-benh-nhan.js") %>"></script>
    </asp:Panel>

    <asp:Panel ID="pnlForm" runat="server">
        <%-- In thẳng ra HTML thay vì dùng Label, để thông tin bệnh nhân không nằm trong ViewState --%>
        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body p-4">
                <div class="d-flex justify-content-between align-items-start mb-3">
                    <h2 class="h5 mb-0"><%: BenhNhanDangKy.HoTen %> <span class="text-muted fw-normal">(<%: BenhNhanDangKy.MaBN %>)</span></h2>
                    <a class="text-nowrap ms-3" runat="server" href="~/TiepNhan/DangKyKham">Chọn bệnh nhân khác</a>
                </div>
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
