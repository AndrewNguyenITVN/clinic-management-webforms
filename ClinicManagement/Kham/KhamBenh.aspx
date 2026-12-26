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

                <%-- Trang có hai form nhỏ; ValidationGroup để nút của phần nào chỉ kiểm tra ô của phần đó --%>
                <asp:Panel ID="pnlNhap" runat="server" DefaultButton="btnLuu">
                    <div class="row g-3">
                        <div class="col-md-9">
                            <asp:Label runat="server" AssociatedControlID="txtChanDoan" CssClass="form-label">Chẩn đoán <span class="text-danger">*</span></asp:Label>
                            <asp:TextBox ID="txtChanDoan" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            <asp:RequiredFieldValidator ID="rfvChanDoan" runat="server" ControlToValidate="txtChanDoan" ValidationGroup="ChanDoan"
                                ErrorMessage="Vui lòng nhập chẩn đoán." CssClass="text-danger small" Display="Dynamic" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtMaICD" CssClass="form-label">Mã ICD-10 <span class="text-danger">*</span></asp:Label>
                            <asp:TextBox ID="txtMaICD" runat="server" CssClass="form-control" MaxLength="6" placeholder="J20.9" autocomplete="off" />
                            <asp:RequiredFieldValidator ID="rfvMaICD" runat="server" ControlToValidate="txtMaICD" ValidationGroup="ChanDoan"
                                ErrorMessage="Vui lòng nhập mã ICD-10." CssClass="text-danger small" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revMaICD" runat="server" ControlToValidate="txtMaICD" ValidationGroup="ChanDoan"
                                ErrorMessage="Mã có dạng J20 hoặc J20.9." CssClass="text-danger small" Display="Dynamic" />
                        </div>
                    </div>
                    <div class="mt-4">
                        <asp:Button ID="btnLuu" runat="server" Text="Lưu" CssClass="btn btn-primary" OnClick="btnLuu_Click" ValidationGroup="ChanDoan" />
                        <%-- Viết "if (!confirm) return false" thay vì "return confirm": lệnh return sẽ bỏ qua Validator phía sau --%>
                        <asp:Button ID="btnHoanThanh" runat="server" Text="Hoàn thành khám" CssClass="btn btn-success" OnClick="btnHoanThanh_Click" ValidationGroup="ChanDoan"
                            OnClientClick="if (!confirm('Hoàn thành khám? Sau đó không sửa được chẩn đoán nữa.')) return false;" />
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlXem" runat="server">
                    <%: LuotKhamDangXem.ChanDoan == null ? "Chưa có chẩn đoán." : LuotKhamDangXem.ChanDoan + " (" + LuotKhamDangXem.MaICD + ")" %>
                </asp:Panel>
            </div>
        </div>

        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body p-4">
                <h2 class="h5 mb-3">Đơn thuốc</h2>
                <%-- Nút trong UpdatePanel gửi về máy chủ bằng AJAX và chỉ phần này được vẽ lại, nên thêm, xóa dòng thuốc
                     không làm chớp trang. Riêng Lưu đơn thuốc vẫn tải lại cả trang, nhờ PostBackTrigger --%>
                <asp:UpdatePanel ID="updDonThuoc" runat="server">
                    <ContentTemplate>
                        <asp:Literal ID="litGhiChuDon" runat="server" Mode="Encode" EnableViewState="false" />

                        <asp:Panel ID="pnlKeDon" runat="server">
                            <asp:Panel ID="pnlThemThuoc" runat="server" DefaultButton="btnThemDong" CssClass="row g-3 mb-3">
                                <div class="col-md-5">
                                    <asp:Label runat="server" AssociatedControlID="ddlThuoc" CssClass="form-label">Thuốc</asp:Label>
                                    <asp:DropDownList ID="ddlThuoc" runat="server" CssClass="form-select" data-nhap-tiep="true" />
                                    <asp:RequiredFieldValidator ID="rfvThuoc" runat="server" ControlToValidate="ddlThuoc" ValidationGroup="ThemThuoc"
                                        ErrorMessage="Vui lòng chọn thuốc." CssClass="text-danger small" Display="Dynamic" />
                                </div>
                                <div class="col-md-2">
                                    <asp:Label runat="server" AssociatedControlID="txtSoLuong" CssClass="form-label">Số lượng</asp:Label>
                                    <asp:TextBox ID="txtSoLuong" runat="server" CssClass="form-control" TextMode="Number" />
                                    <asp:RequiredFieldValidator ID="rfvSoLuong" runat="server" ControlToValidate="txtSoLuong" ValidationGroup="ThemThuoc"
                                        ErrorMessage="Nhập số lượng." CssClass="text-danger small" Display="Dynamic" />
                                    <asp:RangeValidator ID="rgvSoLuong" runat="server" ControlToValidate="txtSoLuong" ValidationGroup="ThemThuoc" Type="Integer"
                                        CssClass="text-danger small" Display="Dynamic" />
                                </div>
                                <div class="col-md-5">
                                    <asp:Label runat="server" AssociatedControlID="txtCachDung" CssClass="form-label">Cách dùng</asp:Label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtCachDung" runat="server" CssClass="form-control" placeholder="Uống 2 lần/ngày sau ăn" autocomplete="off" />
                                        <asp:Button ID="btnThemDong" runat="server" Text="Thêm dòng" CssClass="btn btn-outline-primary"
                                            OnClick="btnThemDong_Click" ValidationGroup="ThemThuoc" />
                                    </div>
                                    <asp:RequiredFieldValidator ID="rfvCachDung" runat="server" ControlToValidate="txtCachDung" ValidationGroup="ThemThuoc"
                                        ErrorMessage="Vui lòng nhập cách dùng." CssClass="text-danger small" Display="Dynamic" />
                                </div>
                            </asp:Panel>

                            <div class="table-responsive">
                                <asp:GridView ID="grvDonTam" runat="server" AutoGenerateColumns="false" ItemType="ClinicManagement.Models.DongDonThuoc"
                                    OnRowCreated="grvDonTam_RowCreated" OnRowDataBound="grvDonTam_RowDataBound" OnRowCommand="grvDonTam_RowCommand"
                                    CssClass="table align-middle mb-0" GridLines="None" EmptyDataText="Chưa có thuốc nào trong đơn.">
                                    <EmptyDataRowStyle CssClass="text-muted" />
                                    <Columns>
                                        <asp:BoundField DataField="TenThuoc" HeaderText="Thuốc" />
                                        <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                                        <asp:BoundField DataField="DonViTinh" HeaderText="Đơn vị" />
                                        <asp:BoundField DataField="TonKho" HeaderText="Tồn kho" />
                                        <asp:BoundField DataField="DonGia" HeaderText="Đơn giá" DataFormatString="{0:#,##0.##}" />
                                        <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:#,##0.##}" />
                                        <asp:BoundField DataField="CachDung" HeaderText="Cách dùng" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Button ID="btnXoaDong" runat="server" Text="Xóa" CssClass="btn btn-sm btn-outline-danger" ViewStateMode="Enabled"
                                                    CommandName="XoaDong" CommandArgument="<%# Item.ThuocId %>" CausesValidation="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <p class="text-end fw-semibold mt-2">Tổng tiền: <asp:Literal ID="litTongTam" runat="server" Mode="Encode" EnableViewState="false" /></p>

                            <asp:Label runat="server" AssociatedControlID="txtLoiDan" CssClass="form-label">Lời dặn</asp:Label>
                            <asp:TextBox ID="txtLoiDan" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                            <asp:Button ID="btnLuuDon" runat="server" Text="Lưu đơn thuốc" CssClass="btn btn-primary mt-3" OnClick="btnLuuDon_Click" CausesValidation="false"
                                OnClientClick="if (!confirm('Lưu đơn thuốc và trừ kho? Sau đó không sửa được đơn nữa.')) return false;" />
                        </asp:Panel>

                        <asp:Panel ID="pnlDon" runat="server">
                            <div class="table-responsive">
                                <asp:GridView ID="grvDon" runat="server" AutoGenerateColumns="false" EnableViewState="false"
                                    CssClass="table align-middle mb-0" GridLines="None">
                                    <Columns>
                                        <asp:BoundField DataField="TenThuoc" HeaderText="Thuốc" />
                                        <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                                        <asp:BoundField DataField="DonViTinh" HeaderText="Đơn vị" />
                                        <asp:BoundField DataField="DonGia" HeaderText="Đơn giá" DataFormatString="{0:#,##0.##}" />
                                        <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:#,##0.##}" />
                                        <asp:BoundField DataField="CachDung" HeaderText="Cách dùng" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <p class="text-end fw-semibold mt-2">Tổng tiền: <asp:Literal ID="litTongTien" runat="server" Mode="Encode" EnableViewState="false" /></p>
                            <p>Lời dặn: <asp:Literal ID="litLoiDan" runat="server" Mode="Encode" EnableViewState="false" /></p>
                            <a class="btn btn-outline-primary" target="_blank" rel="noopener"
                                href="<%: ResolveUrl("~/Kham/InDonThuoc?id=" + LuotKhamDangXem.LuotKhamId) %>">In đơn thuốc</a>
                        </asp:Panel>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnLuuDon" />
                    </Triggers>
                </asp:UpdatePanel>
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

    <script src="<%: ResolveUrl("~/Scripts/cap-nhat-mot-phan.js") %>"></script>

</asp:Content>
