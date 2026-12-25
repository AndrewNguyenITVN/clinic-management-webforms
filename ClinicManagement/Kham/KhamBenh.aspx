<%@ Page Title="Khám bệnh" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KhamBenh.aspx.cs" Inherits="ClinicManagement.Kham.KhamBenh" %>
<%@ Import Namespace="ClinicManagement.Infrastructure" %>
<%@ Import Namespace="ClinicManagement.Models" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-3">
        <h1 class="h3 mb-0">Khám bệnh</h1>
        <a class="btn btn-outline-secondary" runat="server" href="~/Kham/DanhSachCho">Về danh sách chờ</a>
    </div>

    <asp:Panel ID="pnlNoiDung" runat="server">
        <%-- In thẳng ra HTML thay vì dùng Label, để thông tin bệnh nhân không nằm trong ViewState --%>
        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body p-4">
                <h2 class="h5 mb-3">Số <%: LuotKhamDangXem.SoThuTu %> - <%: LuotKhamDangXem.HoTenBenhNhan %> <span class="text-muted fw-normal">(<%: LuotKhamDangXem.MaBN %>)</span></h2>
                <div class="row g-3">
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Ngày sinh</div>
                        <%: LuotKhamDangXem.NgaySinh.ToString("dd/MM/yyyy") %> (<%: DinhDang.TinhTuoi(LuotKhamDangXem.NgaySinh, DateTime.Today) %> tuổi)
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Giới tính</div>
                        <%: LuotKhamDangXem.GioiTinh %>
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Số thẻ BHYT</div>
                        <%: LuotKhamDangXem.SoTheBHYT ?? "Không có" %>
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Trạng thái</div>
                        <%: LuotKhamDangXem.TenTrangThai %>
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Khoa</div>
                        <%: LuotKhamDangXem.TenKhoa %>
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Bác sĩ</div>
                        <%: LuotKhamDangXem.TenBacSi ?? "Chưa phân" %>
                    </div>
                    <div class="col-6 col-lg-3">
                        <div class="text-muted small">Ngày khám</div>
                        <%: LuotKhamDangXem.NgayKham.ToString("dd/MM/yyyy HH:mm") %>
                    </div>
                    <div class="col-12">
                        <div class="text-muted small">Lý do khám</div>
                        <%: LuotKhamDangXem.LyDoKham %>
                    </div>
                </div>
            </div>
        </div>

        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body p-4">
                <h2 class="h5 mb-3">Chẩn đoán</h2>

                <asp:Panel ID="pnlNhap" runat="server">
                    <div class="row g-3">
                        <div class="col-md-9">
                            <asp:Label runat="server" AssociatedControlID="txtChanDoan" CssClass="form-label">Chẩn đoán <span class="text-danger">*</span></asp:Label>
                            <asp:TextBox ID="txtChanDoan" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            <asp:RequiredFieldValidator ID="rfvChanDoan" runat="server" ControlToValidate="txtChanDoan"
                                ErrorMessage="Vui lòng nhập chẩn đoán." CssClass="text-danger small" Display="Dynamic" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtMaICD" CssClass="form-label">Mã ICD-10 <span class="text-danger">*</span></asp:Label>
                            <asp:TextBox ID="txtMaICD" runat="server" CssClass="form-control" MaxLength="6" placeholder="J20.9" autocomplete="off" />
                            <asp:RequiredFieldValidator ID="rfvMaICD" runat="server" ControlToValidate="txtMaICD"
                                ErrorMessage="Vui lòng nhập mã ICD-10." CssClass="text-danger small" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revMaICD" runat="server" ControlToValidate="txtMaICD"
                                ErrorMessage="Mã có dạng J20 hoặc J20.9." CssClass="text-danger small" Display="Dynamic" />
                        </div>
                    </div>
                    <div class="mt-4">
                        <asp:Button ID="btnLuu" runat="server" Text="Lưu" CssClass="btn btn-primary" OnClick="btnLuu_Click" />
                        <%-- Viết "if (!confirm) return false" thay vì "return confirm": lệnh return sẽ bỏ qua Validator phía sau --%>
                        <asp:Button ID="btnHoanThanh" runat="server" Text="Hoàn thành khám" CssClass="btn btn-success" OnClick="btnHoanThanh_Click"
                            OnClientClick="if (!confirm('Hoàn thành khám? Sau đó không sửa được chẩn đoán nữa.')) return false;" />
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlXem" runat="server">
                    <%: LuotKhamDangXem.ChanDoan == null ? "Chưa có chẩn đoán." : LuotKhamDangXem.ChanDoan + " (" + LuotKhamDangXem.MaICD + ")" %>
                </asp:Panel>
            </div>
        </div>

        <div class="card border-0 shadow-sm">
            <div class="card-body p-4">
                <h2 class="h5 mb-3">5 lần khám gần nhất <%: User.IsInRole(VaiTro.Admin) ? "ở mọi khoa" : "tại khoa " + LuotKhamDangXem.TenKhoa %></h2>
                <div class="table-responsive">
                    <asp:GridView ID="grvLichSu" runat="server" AutoGenerateColumns="false" EnableViewState="false"
                        CssClass="table align-middle mb-0" GridLines="None" EmptyDataText="Chưa có lần khám nào trước đây.">
                        <EmptyDataRowStyle CssClass="text-muted" />
                        <Columns>
                            <asp:BoundField DataField="NgayKham" HeaderText="Ngày khám" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="LyDoKham" HeaderText="Lý do khám" />
                            <asp:BoundField DataField="ChanDoan" HeaderText="Chẩn đoán" />
                            <asp:BoundField DataField="MaICD" HeaderText="Mã ICD-10" />
                            <asp:BoundField DataField="TenBacSi" HeaderText="Bác sĩ" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
